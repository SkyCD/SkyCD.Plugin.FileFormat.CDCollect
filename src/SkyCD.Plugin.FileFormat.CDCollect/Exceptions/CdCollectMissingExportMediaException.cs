namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingExportMediaException()
    : CdCollectInvalidFormatException("Export requires Media roots; place loose files and folders inside media first.");
