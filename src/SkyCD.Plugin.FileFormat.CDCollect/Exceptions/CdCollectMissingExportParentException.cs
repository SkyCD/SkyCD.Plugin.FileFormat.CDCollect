using System;
using System.Globalization;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingExportParentException(object? parent)
    : CdCollectInvalidFormatException($"Missing parent '{parent}'."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [Convert.ToString(parent, CultureInfo.InvariantCulture) ?? string.Empty];
}
