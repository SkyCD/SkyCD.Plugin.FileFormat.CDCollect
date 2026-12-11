namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2DuplicateOrMissingTableNameException()
    : CdCollectSqlite2CorruptException("duplicate or missing table name");
