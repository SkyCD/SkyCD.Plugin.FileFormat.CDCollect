namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2InvalidIntegerException(object? name, object? column)
    : CdCollectSqlite2CorruptException($"non-integer {name}.{column}");
