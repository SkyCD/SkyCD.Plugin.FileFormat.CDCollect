using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.CDCollect.Models;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.Plugin.FileFormat.CDCollect.Import;

internal static class CdCollectRecords
{
    internal static async IAsyncEnumerable<CatalogRecord> ReadAsync(
        string path,
        Func<Stream, CancellationToken, CdCollectReportDocument> parse,
        Dictionary<string, object?> metadata,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = File.OpenRead(path);
        var document = await Task.Run(() => parse(source, cancellationToken), cancellationToken).ConfigureAwait(false);
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogRecord((string)row["Id"]!, (string)row["Name"]!, row["Type"] switch
            {
                "Media" => CatalogRecordKind.Media,
                "Folder" => CatalogRecordKind.Folder,
                _ => CatalogRecordKind.File
            })
            {
                ParentId = (string?)row["ParentId"],
                Size = (long)row["Size"]!,
                Properties = new SkyCD.SDK.Properties.PropertiesCollection((Dictionary<string, object?>)row["Properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
