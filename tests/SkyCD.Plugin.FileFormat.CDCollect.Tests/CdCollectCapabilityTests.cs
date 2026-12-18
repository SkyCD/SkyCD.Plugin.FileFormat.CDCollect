using SkyCD.Testing;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDCollect.Tests;

public sealed class CdCollectCapabilityTests
{
    [Fact]
    public async Task WritesAndReadsSQLite3CatalogThroughSdkCapabilities()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("catalog.db");
        var capability = new CdCollectPlugin(TestTemporaryFiles.Instance);
        IFileWriter writer = capability;
        IFileReader reader = capability;

        var bytes = await writer.WriteAsync(path, new InMemoryCatalogRepository(new CatalogRecord[]
        {
            new("disk", "Test disk", CatalogRecordKind.Media),
            new("file", "test.txt", CatalogRecordKind.File)
            {
                ParentId = "disk",
                Size = 24,
                Properties = new SkyCD.SDK.Properties.PropertiesCollection { ["Info"] = "Example" }
            }
        }));

        Assert.Equal(new FileInfo(path).Length, bytes);
        var result = reader.ReadAsync(path);
        var records = await result.Records.ToArrayAsync();
        var disk = Assert.Single(records, record => record.Kind == CatalogRecordKind.Media);
        var file = Assert.Single(records, record => record.Kind == CatalogRecordKind.File);
        Assert.Equal(disk.Id, file.ParentId);
        Assert.Equal("test.txt", file.Name);
        Assert.Equal(24, file.Size);
        Assert.Equal("Example", file.Properties["Info"]);
        Assert.Contains("importSummary", result.Metadata.Keys);
    }
}
