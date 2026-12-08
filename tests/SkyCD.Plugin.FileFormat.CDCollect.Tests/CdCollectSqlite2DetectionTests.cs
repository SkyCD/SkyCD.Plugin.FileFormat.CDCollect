using System;
using System.IO;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDCollect.Tests;

public sealed class CdCollectSqlite2DetectionTests
{
    [Theory]
    [InlineData("version0.db", true)]
    [InlineData("unsupported-columns.db", true)]
    [InlineData("other.db", false)]
    public void CanHandleContent_RecognizesCatalogTablesWithoutRequiringSupportedColumns(string fileName, bool expected)
    {
        using var source = File.OpenRead(Fixture(fileName));
        source.Position = 5;

        Assert.Equal(expected, new CdCollectSqlite2Plugin(TestTemporaryFiles.Instance).CanHandleContent(source, fileName));
        Assert.Equal(5, source.Position);
    }

    [Fact]
    public async Task UnsupportedCatalogSurfacesSqlite2MigrationGuidance()
    {
        const string fileName = "unsupported-columns.db";
        using var source = File.OpenRead(Fixture(fileName));
        var sqlite2 = new CdCollectSqlite2Plugin(TestTemporaryFiles.Instance);
        Assert.False(new CdCollectPlugin(TestTemporaryFiles.Instance).CanHandleContent(source, fileName));
        Assert.True(sqlite2.CanHandleContent(source, fileName));

        var result = await sqlite2.ReadAsync(new FileFormatReadRequest
        {
            FormatId = sqlite2.SupportedFormat.FormatId,
            Source = source,
            FileName = fileName
        });

        Assert.False(result.Success);
        Assert.Contains("Supported layouts", result.Error);
        Assert.Contains("SQLite 2.8-to-3 migration", result.Error);
    }

    private static string Fixture(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "Sqlite2", fileName);
}
