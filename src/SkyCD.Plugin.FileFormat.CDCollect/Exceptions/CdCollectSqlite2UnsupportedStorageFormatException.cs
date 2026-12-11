namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2UnsupportedStorageFormatException(object? format)
    : CdCollectSqlite2VersionException($"SQLite storage format {format}");
