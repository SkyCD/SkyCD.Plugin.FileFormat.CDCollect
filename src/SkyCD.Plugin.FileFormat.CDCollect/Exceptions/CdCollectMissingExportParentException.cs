namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingExportParentException(object? parent)
    : CdCollectInvalidFormatException($"Missing parent '{parent}'.");
