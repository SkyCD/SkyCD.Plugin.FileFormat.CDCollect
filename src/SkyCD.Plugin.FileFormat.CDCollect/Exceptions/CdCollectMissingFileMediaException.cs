namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingFileMediaException()
    : CdCollectCorruptDatabaseException("File entries reference missing media.");
