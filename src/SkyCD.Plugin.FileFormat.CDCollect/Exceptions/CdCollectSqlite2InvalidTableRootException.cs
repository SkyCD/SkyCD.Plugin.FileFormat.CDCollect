namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2InvalidTableRootException(object? name)
    : CdCollectSqlite2CorruptException($"invalid root page for {name}");
