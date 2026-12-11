namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectUnsupportedExportParentException()
    : CdCollectInvalidFormatException("Only folders or packed archives may contain children.");
