using System;
using System.Globalization;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

public sealed class CdCollectMissingHierarchyParentException(object? parentPathKey)
    : CdCollectCorruptDatabaseException($"Missing hierarchy parent '{parentPathKey}'."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [Convert.ToString(parentPathKey, CultureInfo.InvariantCulture) ?? string.Empty];
}
