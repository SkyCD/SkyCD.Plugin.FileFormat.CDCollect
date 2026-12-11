namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectRequiredCdsTableMissingException()
    : CdCollectInvalidFormatException("Required 'cds' table not found in database.");
