namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2UnexpectedFieldCountException(object? name)
    : CdCollectSqlite2CorruptException($"field count does not match table {name}");
