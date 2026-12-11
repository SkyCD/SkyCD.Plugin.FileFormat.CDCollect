namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidCatalogEntryException()
    : CdCollectCorruptDatabaseException("Invalid entry type, size, or duplicate/empty hierarchy key.");
