namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2MissingRecordFieldException()
    : CdCollectSqlite2CorruptException("missing record field");
