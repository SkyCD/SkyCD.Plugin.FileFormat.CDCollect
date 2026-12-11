using System;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect.Exceptions;

/// <summary>
/// Thrown when an unsupported database version is encountered in a CDcollect database.
/// </summary>
public sealed class CdCollectUnsupportedVersionException(int version)
    : NotSupportedException($"CDcollect database version '{version}' is not supported. Export or restore a CDCollect schema-version-4 cds3.db database."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [version];
}
