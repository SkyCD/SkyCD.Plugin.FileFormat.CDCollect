using SkyCD.SDK.FileFormats.DataLoss;
using System.Globalization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using System.Linq;
using System;
using System.IO;
using System.Collections.Generic;

using SkyCD.Plugin.FileFormat.CDCollect.Import;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.SDK.FileFormats.Writing;
using SkyCD.Plugin.FileFormat.CDCollect.Export;
using SkyCD.Plugin.FileFormat.CDCollect.Parsing;

using FsDirectory = SkyCD.IO.FileSystem.Directory;
using FsFile = SkyCD.IO.FileSystem.File;

namespace SkyCD.Plugin.FileFormat.CDCollect;

/// <summary>
/// File format capability plugin for importing and exporting CDcollect SQLite database catalogs (*.db, *.cdcollect).
/// </summary>
public sealed class CdCollectPlugin : IFileReaderCapability, IFileWriterCapability, IContentAwareFileFormatCapability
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

    public async Task<FileFormatDataLossCollection> AssessDataLossAsync(string fileName,
        ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var loss = new FileFormatDataLossCollection();
        loss.Add(FileFormatDataLossCategories.CatalogMetadata, catalog.Properties.Count);
        await foreach (var record in catalog.Items.GetAll(cancellationToken).WithCancellation(cancellationToken))
        {
            if (!string.IsNullOrWhiteSpace(record.Status)) loss.Add(FileFormatDataLossCategories.EntryStatuses);
        }

        return loss;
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
                    using var databaseWorkspace = FsDirectory.CreateTempDirectory("skycd-cdcollect-");
                    using var database = FsFile.CopyToTempFileAsync(stream, databaseWorkspace.GetFilePath("catalog.db")).GetAwaiter().GetResult();
                    database.Stream.Dispose();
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
            (source, token) => CdCollectParser.Parse(source, null, token, sourcePath),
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

        return await Task.Run(() => CdCollectWriter.Write(destinationPath, rows, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }
}
