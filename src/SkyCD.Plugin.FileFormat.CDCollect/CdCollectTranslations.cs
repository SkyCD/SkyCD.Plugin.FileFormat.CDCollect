using SkyCD.SDK.Services;
using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect;

public sealed class CdCollectTranslations : IPluginCapability
{
    public CdCollectTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(CdCollectTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.CDCollect.Translations."));
    }
}
