using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Player.Aimbot
{
    public sealed class AimbotFeature : Feature
    {
        public AimbotFeature()
        {
            Target = Register(new ChoiceOption(
                "target",
                0,
                "choice.aimTarget.fish",
                "choice.aimTarget.players",
                "choice.aimTarget.both"));

            FieldOfView = Register(new FloatOption("fieldOfView", 90f, 5f, 180f));
            FieldOfView.Suffix = "deg";

            Smoothing = Register(new FloatOption("smoothing", 0.35f, 0f, 1f));

            MaxDistance = Register(new FloatOption("maxDistance", 150f, 10f, 500f));
            MaxDistance.Suffix = "m";

            VisibleOnly = Register(new BoolOption("visibleOnly", true));

            RequireWeapon = Register(new BoolOption("requireWeapon", true));
        }

        public ChoiceOption Target { get; }

        public FloatOption FieldOfView { get; }

        public FloatOption Smoothing { get; }

        public FloatOption MaxDistance { get; }

        public BoolOption VisibleOnly { get; }

        public BoolOption RequireWeapon { get; }

        public override string Id => "aimbot";

        public override FeatureCategory Category => FeatureCategory.Player;
    }
}
