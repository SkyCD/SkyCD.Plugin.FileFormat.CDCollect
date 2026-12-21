using SkyCD.SDK.FileSystem.Temporary;
using SkyCD.SDK.Database.Catalog;
using System;
using System.IO;
using System.Collections.Generic;

using SkyCD.Plugin.FileFormat.CDCollect.Import;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.CDCollect.Parsing;

namespace SkyCD.Plugin.FileFormat.CDCollect;

/// <summary>Assembly-discovered, read-only legacy SQLite 2 catalog capability.</summary>
public sealed class CdCollectSqlite2Plugin(ITemporaryFileService temporaryFiles) : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat => new(
        FormatId: "cdcollect-sqlite2", DisplayName: "Legacy CDCollect SQLite 2 Catalog (cds.db)",
        Extensions: [".db"], MimeTypes: ["application/x-cdcollect-sqlite2"], CanRead: true, CanWrite: false);

    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead || !stream.CanSeek) return false;
        var position = stream.Position;
        try
        {
            stream.Position = 0;
            Span<byte> header = stackalloc byte[CdCollectSqlite2Source.Signature.Length];
            if (stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false) != header.Length ||
                !header.SequenceEqual(CdCollectSqlite2Source.Signature)) return false;
            CdCollectSqlite2Parser.ValidateCatalogTables(stream);
            return true;
        }
        catch (Exception) { return false; }
        finally { stream.Position = position; }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(CdCollectRecords.ReadAsync(sourcePath,
            (source, token) => CdCollectSqlite2Parser.Parse(temporaryFiles, source, null, token, sourcePath),
            metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }
}
