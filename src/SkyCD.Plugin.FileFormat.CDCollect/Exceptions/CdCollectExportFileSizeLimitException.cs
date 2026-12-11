namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectExportFileSizeLimitException(string? name)
    : CdCollectInvalidFormatException($"Entry '{name}' exceeds CDCollect's signed 32-bit size limit.");
