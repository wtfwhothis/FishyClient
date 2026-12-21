using FishyClient.Core;

namespace FishyClient.Features.Visuals.ScreenShake
{
    public sealed class DisableScreenShakeFeature : Feature
    {
        public override string Id => "disableScreenShake";

        public override FeatureCategory Category => FeatureCategory.Visuals;
    }
}