using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine.InputSystem;

namespace FishyClient.Features.Settings.Appearance
{
    public sealed class AppearanceFeature : Feature
    {
        public AppearanceFeature()
            : base(true)
        {
            Language = Register(new ChoiceOption(
                "language",
                0,
                "choice.language.english",
                "choice.language.french"));

            Accent = Register(new ChoiceOption(
                "accent",
                0,
                "choice.accent.chart",
                "choice.accent.sonar",
                "choice.accent.seafoam",
                "choice.accent.buoy",
                "choice.accent.depth"));

            UiScale = Register(new FloatOption("uiScale", 1f, 0.8f, 1.4f));
            UiScale.Suffix = "x";
            PanelOpacity = Register(new FloatOption("panelOpacity", 1f, 0.6f, 1f));
            ShowNotifications = Register(new BoolOption("showNotifications", true));
            MenuKey = Register(new KeyOption("menuKey", Key.F5));
        }

        public override string Id => "appearance";

        public override FeatureCategory Category => FeatureCategory.Settings;

        public override bool IsToggleable => false;

        public ChoiceOption Language { get; }

        public ChoiceOption Accent { get; }

        public FloatOption UiScale { get; }

        public FloatOption PanelOpacity { get; }

        public BoolOption ShowNotifications { get; }

        public KeyOption MenuKey { get; }

        public override void OnInitialized()
        {
            UiSettings.MenuKey = MenuKey;

            Language.Changed += Apply;
            Accent.Changed += Apply;
            UiScale.Changed += Apply;
            PanelOpacity.Changed += Apply;
            ShowNotifications.Changed += Apply;

            Apply();
        }

        private void Apply()
        {
            Strings.ActivateAt(Language.Index);
            UiSettings.AccentIndex = Accent.Index;
            UiSettings.Scale = UiScale.Value;
            UiSettings.PanelOpacity = PanelOpacity.Value;
            UiSettings.ShowNotifications = ShowNotifications.Value;
        }
    }
}
