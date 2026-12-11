namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2InvalidTableColumnsException(object? name)
    : CdCollectSqlite2VersionException($"unrecognized {name} columns");
