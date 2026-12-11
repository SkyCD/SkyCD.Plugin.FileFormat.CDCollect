namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingHierarchyParentException(object? parentPathKey)
    : CdCollectCorruptDatabaseException($"Missing hierarchy parent '{parentPathKey}'.");
