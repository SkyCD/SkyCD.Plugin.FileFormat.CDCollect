[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.CDCollect?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.CDCollect?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# CDCollect Fileformats

This plugin lets SkyCD open catalogs made by [CDCollect](https://sourceforge.net/projects/cdcollect/),
a free CD and DVD cataloging program for Linux desktops, and to save your own catalog in the same
format. A CDCollect catalog is a single database file, usually named `cds3.db`, and the plugin reads
the current layout as well as the older layout earlier CDCollect versions wrote. Importing brings in
the discs, their folders and files, sizes, dates and the notes each entry carries. Saving writes a new
catalog file in the current layout; the file you opened is never changed.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "CDCollect Fileformats" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.CDCollect.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, the database reader libraries, and the `runtimes` folder holding the
   native library those libraries need) into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK assembly,
   because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists every
released version, so the marketplace route is the simplest one.

## Opening and saving a catalog

Choose **File → Open…** (`Ctrl+O`) and set the file type list to **CDcollect Catalog (\*.db,
\*.cdcollect)**, **Legacy CDCollect SQLite 2 Catalog (cds.db)** or **All supported files**, then pick a
catalog file, for example `cds3.db`. Both layouts use the `.db` extension, so SkyCD reads the file
itself and picks the reader that fits it.

To write a catalog, choose **File → Save as…** (`F12`) and pick **CDcollect Catalog (\*.db,
\*.cdcollect)**. The plugin adds no settings page and no window of its own.

## What this plugin supports

Imported from a catalog:

- **Discs**: each disc becomes a top level entry named after the disc, or `CD <number>` when the
  catalog stored no name.
- **Folders and files** on that disc, nested as the catalog recorded them. Folders carry no size, and
  a disc entry shows the total size of the files inside it.
- **Disc details** on Properties (`Alt+Enter`): the keywords, also copied to `Comments`; the recorded
  date as `Date`, `DateAdded` and `DateCreated` in `yyyy-MM-dd` form when the catalog stored a year;
  and the icon name in `Icon`.
- **Entry details**: `MimeType` and `Mime` for the file type, `Location` and `Path` for the folder on
  the disc, and `IsPacked` and `Packed` for a packed archive.
- **Notes text**: the notes a catalog stores for an entry arrive as `Info` and as `Comments`. Lines
  inside those notes written as `key: value` become properties of their own, so `Artist`, `Album`,
  `Title`, `Year`, `Genre`, `Track`, `Duration`, `Dimensions`, `Framerate`, `VideoFormat`,
  `AudioFormat`, `Channels`, `SampleRate` and `Bitrate` appear separately when the notes carry them.
  A resolution, a playing time and a bitrate are also picked up from unlabelled text.
- **Where an entry belongs**: every folder and file entry keeps `CdCollectMediaId` for its disc and
  `CdCollectPath` for its position in the catalog tree, which helps when you compare the import with
  the original catalog.
- **Cover images**: when the catalog folder holds a `thumbs` folder with matching PNG files, the entry
  picks up its image as a `Thumbnail` value.

Saved to a catalog file:

- **Discs**: your top level entries, each with its name, keywords or comments, the year, month and day
  taken from a `Date`, `DateAdded` or `DateCreated` property, and its icon.
- **Folders and files** under each disc, each with its name, size, notes text, file type, folder
  location and packed flag. An entry with no folder location of its own inherits the location of the
  folder it sits in.
- Nothing else leaves SkyCD. Every property the entry carries beyond those fields stays in the SkyCD
  catalog, along with your tags, location assignments and status values. The notes text is written as
  the entry's information, so the details it holds survive in that text.

Not supported:

- **Changing the catalog you opened**: SkyCD opens it read-only, and saving writes a new file.
- **Other catalog versions**: only the version 4 layout imports, along with older layouts that carry
  no version marker at all. Any other version produces an error telling you to export or restore a
  version 4 catalog.
- **Layouts the plugin cannot read**: a catalog whose stored columns the plugin does not know produces
  an error telling you to migrate it before importing.
- **Half imported catalogs**: an entry with an unknown type, a negative size, a repeated tree position
  or a missing parent stops the import with an error. So does a catalog with no discs, or one whose
  files point at a disc the catalog does not list.
- **Entries over 2147483647 bytes**: the catalog format stores a size in a signed 32-bit number, so a
  larger entry stops the save.
- **Shapes the format cannot express**: every top level entry must be a disc, only folders and packed
  archives can hold other entries, and a hierarchy with a cycle or an entry no disc leads to stops the
  save.
- **Helper programs**: the external programs a catalog lists for reading file details and unpacking
  archives are neither imported nor saved.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses:

- [SQLitePCLRaw.lib.e_sqlite3](third-party-licenses/SQLitePCLRaw.lib.e_sqlite3) (Apache-2.0)

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.CDCollect/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK`, `SkyCD.Testing` and `SkyCD.Native.Sqlite2` packages, so
  no SkyCD checkout is needed. Restore needs access to the SkyCD GitHub Packages feed configured in
  `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.CDCollect/SkyCD.Plugin.FileFormat.CDCollect.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.CDCollect.Tests/SkyCD.Plugin.FileFormat.CDCollect.Tests.csproj -c Release

  The tests create their own current-layout catalog files in code and read small checked-in
  older-layout fixture files, so running them needs no CDCollect installation.