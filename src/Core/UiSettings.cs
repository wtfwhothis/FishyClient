using FishyClient.Options;

namespace FishyClient.Core
{
    public static class UiSettings
    {
        public static float Scale { get; set; } = 1f;

        public static float PanelOpacity { get; set; } = 1f;

        public static bool ShowNotifications { get; set; } = true;

        public static bool IsMenuOpen { get; set; }

        public static int AccentIndex { get; set; }

        public static KeyOption MenuKey { get; set; }

        public static KeyOption PanicKey { get; set; }
    }
}
