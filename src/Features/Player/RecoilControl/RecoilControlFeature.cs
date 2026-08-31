using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.RecoilControl
{
    public sealed class RecoilControlFeature : Feature
    {
        public RecoilControlFeature()
        {
            CameraRecoil = Register(new FloatOption("cameraRecoil", 0f, 0f, 1f));
            CameraRecoil.Suffix = "x";

            ViewmodelSway = Register(new FloatOption("viewmodelSway", 0f, 0f, 1f));
            ViewmodelSway.Suffix = "x";

            SpreadMultiplier = Register(new FloatOption("spreadMultiplier", 0f, 0f, 1f));
            SpreadMultiplier.Suffix = "x";

            PelletCount = Register(new IntOption("pelletCount", 1, 1, 12));
        }

        public FloatOption CameraRecoil { get; }

        public FloatOption ViewmodelSway { get; }

        public FloatOption SpreadMultiplier { get; }

        public IntOption PelletCount { get; }

        public override string Id => "recoilControl";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
