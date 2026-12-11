namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectUnreadableSourceException()
    : CdCollectCorruptDatabaseException("Stream is not readable.");
