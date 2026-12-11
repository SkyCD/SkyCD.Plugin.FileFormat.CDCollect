namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2DuplicateColumnException(object? name)
    : CdCollectSqlite2CorruptException($"duplicate column in {name}");
