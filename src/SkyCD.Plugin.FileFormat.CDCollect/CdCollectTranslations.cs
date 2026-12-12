using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDCollect;

public sealed class CdCollectTranslations : IPluginCapability
{
    public CdCollectTranslations(ITranslationRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(CdCollectTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.CDCollect.Translations."));
    }
}
