using UnityEngine;

namespace FishyClient.Ui.Theme
{
    public static class Palette
    {
        private static readonly Color[] Accents =
        {
            new Color(0.933f, 0.298f, 0.518f),
            new Color(0.941f, 0.659f, 0.188f),
            new Color(0.247f, 0.749f, 0.624f),
            new Color(0.949f, 0.392f, 0.235f),
            new Color(0.298f, 0.608f, 0.910f),
        };

        public static int AccentIndex { get; set; }

        public static float Opacity { get; set; } = 1f;

        public static Color Accent => Accents[Mathf.Clamp(AccentIndex, 0, Accents.Length - 1)];

        public static Color OnAccent
        {
            get
            {
                var accent = Accent;
                var luminance = accent.r * 0.299f + accent.g * 0.587f + accent.b * 0.114f;
                return luminance > 0.55f ? new Color(0.055f, 0.055f, 0.059f) : new Color(1f, 1f, 1f);
            }
        }

        public static Color AccentMuted => WithAlpha(Accent, 0.45f);

        public static Color Backdrop => new Color(0f, 0f, 0f, 0.66f * Opacity);

        public static Color Window => Surface(0.055f, 0.055f, 0.059f);

        public static Color Sidebar => Surface(0.086f, 0.086f, 0.094f);

        public static Color Panel => Surface(0.114f, 0.114f, 0.125f);

        public static Color CardHover => Surface(0.157f, 0.157f, 0.173f);

        public static Color Control => Surface(0.196f, 0.196f, 0.216f);

        public static Color Rule => new Color(0.239f, 0.239f, 0.263f, 0.9f * Opacity);

        public static Color BorderStrong => new Color(0.302f, 0.302f, 0.333f, 0.95f * Opacity);

        public static Color TextPrimary => new Color(0.953f, 0.953f, 0.961f);

        public static Color TextSecondary => new Color(0.729f, 0.729f, 0.753f);

        public static Color TextMuted => new Color(0.545f, 0.545f, 0.576f);

        public static Color Success => new Color(0.302f, 0.784f, 0.549f);

        public static Color Warning => new Color(0.941f, 0.659f, 0.188f);

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        public static Color Fade(Color color, float multiplier)
        {
            color.a *= multiplier;
            return color;
        }

        private static Color Surface(float red, float green, float blue)
        {
            return new Color(red, green, blue, Opacity);
        }
    }
}
