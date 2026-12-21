using SkyCD.Testing;
using SkyCD.SDK.Database.Catalog.Items;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using SkyCD.SDK.FileFormats.Reading;
using SkyCD.SDK.FileFormats.Writing;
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
        IFileWriterCapability writer = capability;
        IFileReaderCapability reader = capability;

        var bytes = await writer.WriteAsync(path, new InMemoryCatalogRepository(new CatalogItem[]
        {
            new("disk", "Test disk", CatalogItemKind.Media),
            new("file", "test.txt", CatalogItemKind.File)
            {
                ParentId = "disk",
                Size = 24,
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection { ["Info"] = "Example" }
            }
        }));

        Assert.Equal(new FileInfo(path).Length, bytes);
        using var result = new InMemoryCatalogRepository();
        await reader.ReadAsync(path, result);
        var records = await result.Items.GetAll().ToArrayAsync();
        var disk = Assert.Single(records, record => record.Kind == CatalogItemKind.Media);
        var file = Assert.Single(records, record => record.Kind == CatalogItemKind.File);
        Assert.Equal(disk.Id, file.ParentId);
        Assert.Equal("test.txt", file.Name);
        Assert.Equal(24, file.Size);
        Assert.Equal("Example", file.Properties["Info"]);
        Assert.Contains("importSummary", result.Properties.Keys);
    }
}
