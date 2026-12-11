namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectSqliteOpenException(object? detail)
    : CdCollectCorruptDatabaseException($"Failed to open SQLite database: {detail}");
