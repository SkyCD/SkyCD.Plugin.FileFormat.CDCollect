namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectExportHierarchyCycleException()
    : CdCollectInvalidFormatException("Catalog hierarchy contains a cycle.");
