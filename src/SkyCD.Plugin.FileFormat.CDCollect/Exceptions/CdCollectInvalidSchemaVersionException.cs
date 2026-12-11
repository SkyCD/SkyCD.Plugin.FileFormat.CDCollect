namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidSchemaVersionException()
    : CdCollectCorruptDatabaseException("Expected exactly one integer schema version. Restore a valid version-4 backup.");
