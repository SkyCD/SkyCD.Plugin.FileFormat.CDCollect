namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2InvalidTableDefinitionException(object? name)
    : CdCollectSqlite2VersionException($"unrecognized {name} definition");
