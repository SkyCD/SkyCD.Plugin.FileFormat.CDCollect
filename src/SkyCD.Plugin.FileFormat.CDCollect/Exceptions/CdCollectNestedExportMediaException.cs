namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectNestedExportMediaException()
    : CdCollectInvalidFormatException("Nested media cannot be represented in CDCollect.");
