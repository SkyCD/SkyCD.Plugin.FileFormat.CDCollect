namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectUnreachableExportHierarchyException()
    : CdCollectInvalidFormatException("Catalog contains an unreachable hierarchy or cycle.");
