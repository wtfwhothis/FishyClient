using System.Linq;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine.InputSystem;

namespace FishyClient.Features.Settings.QuickAccess
{
    public sealed class QuickAccessFeature : Feature
    {
        public QuickAccessFeature()
            : base(true)
        {
            PanicKey = Register(new KeyOption("panicKey", Key.None));
            DisableAll = Register(new CommandOption("disableAll", DisableEveryToggle));
        }

        public override string Id => "quickAccess";

        public override FeatureCategory Category => FeatureCategory.Settings;

        public override bool IsToggleable => false;

        public KeyOption PanicKey { get; }

        public CommandOption DisableAll { get; }

        public override void OnInitialized()
        {
            UiSettings.PanicKey = PanicKey;
        }

        public static void DisableEveryToggle()
        {
            var stopped = 0;
            foreach (var feature in FeatureRegistry.All.Where(feature => feature.IsToggleable && feature.Enabled.Value))
            {
                feature.Enabled.Value = false;
                stopped++;
            }

            Notifier.Push(
                stopped == 0
                    ? Strings.Get("notify.nothingActive")
                    : Strings.Format("notify.allDisabled", stopped),
                stopped == 0 ? NotificationKind.Info : NotificationKind.Success);
        }
    }
}
