using FishyClient.Core;

namespace FishyClient.Ui.Theme
{
    public static class ThemeSync
    {
        public static void Apply()
        {
            Palette.AccentIndex = UiSettings.AccentIndex;
            Palette.Opacity = UiSettings.PanelOpacity;
            Skin.Ensure(UiSettings.Scale);
        }
    }
}
