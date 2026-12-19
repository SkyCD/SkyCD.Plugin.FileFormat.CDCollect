using System.Globalization;
using SkyCD.SDK.Models;
using System.Linq;
using SkyCD.SDK.Services;
using System;
using System.IO;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.Plugin.FileFormat.CDCollect.Import;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.Plugin.FileFormat.CDCollect.Export;
using SkyCD.Plugin.FileFormat.CDCollect.Parsing;

namespace SkyCD.Plugin.FileFormat.CDCollect;

/// <summary>
/// File format capability plugin for importing and exporting CDcollect SQLite database catalogs (*.db, *.cdcollect).
/// </summary>
public sealed class CdCollectPlugin(IPluginTemporaryFileService temporaryFiles) : IFileReader, IFileWriter, IContentAwareFileFormatCapability
{
    private static readonly byte[] SqliteHeader = "SQLite format 3\0"u8.ToArray();

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "cdcollect-db",
            DisplayName: "CDcollect Catalog (*.db, *.cdcollect)",
            Extensions: [".db", ".cdcollect"],
            MimeTypes: ["application/x-sqlite3", "application/vnd.sqlite3", "application/x-cdcollect"],
            CanRead: true,
            CanWrite: true);

    public async Task<IReadOnlyList<FileFormatDataLossItem>> AssessDataLossAsync(string fileName,
        ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var records = catalog.Items.GetAll(cancellationToken);
        var entries = new List<FileFormatDataLossEntry>();
        await foreach (var record in records.WithCancellation(cancellationToken))
        {
            var properties = record.Properties.ToDictionary(static pair => pair.Key,
                static pair => Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparer.Ordinal);
            entries.Add(new FileFormatDataLossEntry(record.Id, record.ParentId, record.Name, record.Kind.ToString(),
                record.Size, record.Status, properties)
            { ContentsState = record.ContentsState.ToString() });
        }

        return FileFormatDataLossAssessmentBuilder.AssessEntries(
            new FileFormatDataLossRequest(SupportedFormat.FormatId, fileName, entries, [], CultureInfo.CurrentUICulture.Name),
            FileFormatEntryFieldSupport.Id | FileFormatEntryFieldSupport.ParentId |
            FileFormatEntryFieldSupport.Kind | FileFormatEntryFieldSupport.Size | FileFormatEntryFieldSupport.Properties);
    }

    /// <summary>
    /// Inspects the stream content to verify if it represents a CDcollect SQLite database.
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead || !stream.CanSeek)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            stream.Position = 0;
            var header = new byte[16];
            var bytesRead = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
            if (bytesRead < 16)
            {
                return false;
            }

            for (var i = 0; i < 16; i++)
            {
                if (header[i] != SqliteHeader[i])
                {
                    return false;
                }
            }

            // Confirm the catalog schema; a SQLite header alone is not format detection.
            if (stream.CanSeek)
            {
                try
                {
                    stream.Position = 0;
                    using var database = temporaryFiles.CopyFromAsync(stream, "catalog.db").GetAwaiter().GetResult();
                    using var conn = new SqliteConnection(
                        $"Data Source={database.Path};Mode=ReadOnly;Pooling=False");
                    conn.Open();
                    return CdCollectParser.HasCatalogSchema(conn);
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(CdCollectRecords.ReadAsync(sourcePath,
            (source, token) => CdCollectParser.Parse(temporaryFiles, source, null, token, sourcePath),
            metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    public async Task<long> WriteAsync(
        string destinationPath,
        ICatalog catalog,
        CancellationToken cancellationToken = default)
    {
        var records = catalog.Items.GetAll(cancellationToken);
        var rows = new List<CatalogItem>();
        await foreach (var record in records.WithCancellation(cancellationToken))
        {
            rows.Add(record);
        }

        return await Task.Run(() => CdCollectWriter.Write(temporaryFiles, destinationPath, rows, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }
}
