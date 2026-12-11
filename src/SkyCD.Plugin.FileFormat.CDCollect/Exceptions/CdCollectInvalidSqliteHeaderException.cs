namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidSqliteHeaderException()
    : CdCollectInvalidFormatException("Stream does not contain a valid SQLite 3 database header.");
