using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;

namespace FishyClient.Features.Fun.CreditsRoll
{
    public sealed class CreditsRollFeature : Feature
    {
        private static readonly AccessTools.FieldRef<EndGameEffects> EffectsInstance =
            AccessTools.StaticFieldRefAccess<EndGameEffects>(AccessTools.Field(typeof(EndGameEffects), "_instance"));

        public CreditsRollFeature()
            : base(true)
        {
            ShowCredits = Register(new CommandOption("showCredits", ExecuteShowCredits));
            HideCredits = Register(new CommandOption("hideCredits", ExecuteHideCredits));

            ShowCredits.EnabledWhen = () => GameState.IsInGame && !EndGameEffects.IsShowingEndGame;
            HideCredits.EnabledWhen = () => EndGameEffects.IsShowingEndGame;
        }

        public override string Id => "creditsRoll";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public CommandOption ShowCredits { get; }

        public CommandOption HideCredits { get; }

        private void ExecuteShowCredits()
        {
            if (GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostBlockedCredits"), NotificationKind.Warning);
                return;
            }

            if (!(bool)EffectsInstance())
            {
                Notifier.Push(Strings.Get("notify.creditsUnavailable"), NotificationKind.Warning);
                return;
            }

            EndGameEffects.OnShowCredits();
            Notifier.Push(Strings.Get("notify.creditsRolling"), NotificationKind.Success);
        }

        private void ExecuteHideCredits()
        {
            if (!(bool)EffectsInstance())
            {
                Notifier.Push(Strings.Get("notify.creditsUnavailable"), NotificationKind.Warning);
                return;
            }

            EndGameEffects.OnCreditsStopping();
            EndGameEffects.OnHideCredits();
            Notifier.Push(Strings.Get("notify.creditsStopped"), NotificationKind.Info);
        }
    }
}
