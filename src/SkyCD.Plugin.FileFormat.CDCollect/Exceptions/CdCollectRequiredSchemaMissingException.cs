namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectRequiredSchemaMissingException()
    : CdCollectInvalidFormatException("Required catalog tables or columns are missing; expected a CDCollect cds3.db database.");
