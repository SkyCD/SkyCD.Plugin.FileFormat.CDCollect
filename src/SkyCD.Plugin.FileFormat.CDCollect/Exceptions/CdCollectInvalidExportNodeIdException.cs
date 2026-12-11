namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectInvalidExportNodeIdException()
    : CdCollectInvalidFormatException("Export requires nonempty, unique node IDs.");
