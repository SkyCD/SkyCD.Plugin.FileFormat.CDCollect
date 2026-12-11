namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidExportPayloadException()
    : CdCollectInvalidFormatException("Export requires a catalog row array.");
