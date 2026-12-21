using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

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
