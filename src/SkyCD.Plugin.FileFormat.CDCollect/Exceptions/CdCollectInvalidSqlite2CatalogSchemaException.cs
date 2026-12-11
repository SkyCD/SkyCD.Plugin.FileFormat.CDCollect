namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidSqlite2CatalogSchemaException()
    : CdCollectInvalidFormatException("SQLite 2 database does not contain the CDCollect cds/files catalog schema.");
