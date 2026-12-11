namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2UnsupportedCatalogVersionException(string version)
    : CdCollectSqlite2VersionException(version);
