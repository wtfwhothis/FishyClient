using FishyClient.Core;

namespace FishyClient.Features.Visuals.CameraSway
{
    public sealed class DisableCameraSwayFeature : Feature
    {
        public override string Id => "disableCameraSway";

        public override FeatureCategory Category => FeatureCategory.Visuals;
    }
}