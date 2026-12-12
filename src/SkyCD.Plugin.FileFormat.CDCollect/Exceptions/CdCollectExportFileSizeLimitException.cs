using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectExportFileSizeLimitException(string? name)
    : CdCollectInvalidFormatException($"Entry '{name}' exceeds CDCollect's signed 32-bit size limit."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [name ?? string.Empty];
}
