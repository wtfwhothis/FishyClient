using FishyClient.Core;

namespace FishyClient.Features.Visuals.DisableWaterSplash
{
    public sealed class DisableWaterSplashFeature : Feature
    {
        public override string Id => "disableWaterSplash";

        public override FeatureCategory Category => FeatureCategory.Visuals;
    }
}