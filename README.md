# CDCollect plugin for SkyCD

Open CDCollect catalogs made with SQLite 2 or SQLite 3. Save catalogs in the SQLite 3 format.

[Visit the CDCollect project](https://sourceforge.net/projects/cdcollect/).

## Install and use

Open the plugin marketplace in SkyCD 3 Options, search for **CDCollect**, and install the plugin. Select the catalog or report you want to import in SkyCD. Use the original application to export a report if your catalog version needs one.

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.FileFormat.CDCollect.Tests/SkyCD.Plugin.FileFormat.CDCollect.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.
