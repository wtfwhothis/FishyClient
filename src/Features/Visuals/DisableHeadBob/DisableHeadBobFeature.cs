using FishyClient.Core;

namespace FishyClient.Features.Visuals.DisableHeadBob
{
    public sealed class DisableHeadBobFeature : Feature
    {
        public override string Id => "disableHeadBob";

        public override FeatureCategory Category => FeatureCategory.Visuals;
    }
}