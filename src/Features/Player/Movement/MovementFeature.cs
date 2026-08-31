using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.Movement
{
    public sealed class MovementFeature : Feature
    {
        public MovementFeature()
        {
            OverrideSpeed = Register(new BoolOption("overrideSpeed", false));

            SpeedMultiplier = Register(new FloatOption("speedMultiplier", 2f, 1f, 10f));
            SpeedMultiplier.Suffix = "x";
            SpeedMultiplier.VisibleWhen = () => OverrideSpeed.Value;

            InfiniteJump = Register(new BoolOption("infiniteJump", false));

            JumpMultiplier = Register(new FloatOption("jumpMultiplier", 1f, 1f, 5f));
            JumpMultiplier.Suffix = "x";

            NoDrown = Register(new BoolOption("noDrown", false));
        }

        public BoolOption OverrideSpeed { get; }

        public FloatOption SpeedMultiplier { get; }

        public BoolOption InfiniteJump { get; }

        public FloatOption JumpMultiplier { get; }

        public BoolOption NoDrown { get; }

        public override string Id => "movement";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
