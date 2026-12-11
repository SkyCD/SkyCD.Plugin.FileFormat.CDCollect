namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2MissingTableException(object? name)
    : CdCollectSqlite2VersionException($"missing table {name}");
