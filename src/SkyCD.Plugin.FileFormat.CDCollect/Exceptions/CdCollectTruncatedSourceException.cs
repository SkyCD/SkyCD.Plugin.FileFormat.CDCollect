namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectTruncatedSourceException()
    : CdCollectCorruptDatabaseException("File is empty or truncated.");
