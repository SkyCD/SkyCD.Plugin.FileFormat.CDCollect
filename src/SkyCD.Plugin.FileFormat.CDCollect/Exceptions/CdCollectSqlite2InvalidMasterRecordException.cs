namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqlite2InvalidMasterRecordException()
    : CdCollectSqlite2CorruptException("invalid sqlite_master record");
