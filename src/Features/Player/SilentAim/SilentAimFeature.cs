using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.SilentAim
{
    public sealed class SilentAimFeature : Feature
    {
        public SilentAimFeature()
        {
            Target = Register(new ChoiceOption(
                "target",
                0,
                "choice.aimTarget.fish",
                "choice.aimTarget.players",
                "choice.aimTarget.both"));

            FieldOfView = Register(new FloatOption("fieldOfView", 120f, 5f, 180f));
            FieldOfView.Suffix = "deg";

            MaxDistance = Register(new FloatOption("maxDistance", 200f, 10f, 500f));
            MaxDistance.Suffix = "m";

            VisibleOnly = Register(new BoolOption("visibleOnly", false));
        }

        public ChoiceOption Target { get; }

        public FloatOption FieldOfView { get; }

        public FloatOption MaxDistance { get; }

        public BoolOption VisibleOnly { get; }

        public override string Id => "silentAim";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
