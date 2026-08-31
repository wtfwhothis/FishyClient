using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Fun.CheatConsole
{
    public sealed class CheatConsoleFeature : Feature
    {
        public CheatConsoleFeature()
        {
            ForceDevAccess = Register(new BoolOption("forceDevAccess", true));
        }

        public override string Id => "cheatConsole";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public BoolOption ForceDevAccess { get; }

        protected override void OnActivated()
        {
            ClientSettings.ToggleCheats(true);
            Notifier.Push(Strings.Get("notify.cheatsUnlocked"), NotificationKind.Success);
        }

        protected override void OnDeactivated()
        {
            ClientSettings.ToggleCheats(false);
        }
    }
}
