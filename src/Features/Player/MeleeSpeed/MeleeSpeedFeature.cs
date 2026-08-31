using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.MeleeSpeed
{
    public sealed class MeleeSpeedFeature : Feature
    {
        public MeleeSpeedFeature()
        {
            IgnoreSwingGate = Register(new BoolOption("ignoreSwingGate", true));

            SwingSpeed = Register(new FloatOption("swingSpeed", 2f, 1f, 6f));
            SwingSpeed.Suffix = "x";

            Reach = Register(new FloatOption("reach", 1f, 1f, 4f));
            Reach.Suffix = "x";
        }

        public BoolOption IgnoreSwingGate { get; }

        public FloatOption SwingSpeed { get; }

        public FloatOption Reach { get; }

        public override string Id => "meleeSpeed";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
