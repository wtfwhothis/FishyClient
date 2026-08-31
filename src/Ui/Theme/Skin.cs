using UnityEngine;

namespace FishyClient.Ui.Theme
{
    public static class Skin
    {
        private static float _builtScale = -1f;

        public static GUIStyle Title { get; private set; }

        public static GUIStyle Tagline { get; private set; }

        public static GUIStyle SectionTitle { get; private set; }

        public static GUIStyle CardTitle { get; private set; }

        public static GUIStyle Body { get; private set; }

        public static GUIStyle Caption { get; private set; }

        public static GUIStyle Badge { get; private set; }

        public static GUIStyle BadgeRight { get; private set; }

        public static GUIStyle Readout { get; private set; }

        public static GUIStyle Centered { get; private set; }

        public static GUIStyle SearchField { get; private set; }

        public static void Ensure(float scale)
        {
            if (Mathf.Approximately(_builtScale, scale) && Title != null)
            {
                return;
            }

            _builtScale = scale;

            Title = Build(Mathf.RoundToInt(17f * scale), FontStyle.Bold, TextAnchor.MiddleLeft);
            Tagline = Build(Mathf.RoundToInt(9f * scale), FontStyle.Normal, TextAnchor.MiddleLeft);
            SectionTitle = Build(Mathf.RoundToInt(15f * scale), FontStyle.Bold, TextAnchor.MiddleLeft);
            CardTitle = Build(Mathf.RoundToInt(13f * scale), FontStyle.Normal, TextAnchor.MiddleLeft);
            Body = Build(Mathf.RoundToInt(11f * scale), FontStyle.Normal, TextAnchor.MiddleLeft);
            Caption = Build(Mathf.RoundToInt(11f * scale), FontStyle.Normal, TextAnchor.UpperLeft);
            Badge = Build(Mathf.RoundToInt(9f * scale), FontStyle.Bold, TextAnchor.MiddleLeft);
            BadgeRight = Build(Mathf.RoundToInt(9f * scale), FontStyle.Bold, TextAnchor.MiddleRight);
            Readout = Build(Mathf.RoundToInt(12f * scale), FontStyle.Bold, TextAnchor.MiddleRight);
            Centered = Build(Mathf.RoundToInt(11f * scale), FontStyle.Normal, TextAnchor.MiddleCenter);

            SearchField = Build(Mathf.RoundToInt(11f * scale), FontStyle.Normal, TextAnchor.MiddleLeft);
            SearchField.padding = new RectOffset(8, 8, 0, 0);
            SearchField.normal.background = null;
            SearchField.focused.background = null;
            SearchField.hover.background = null;
            SearchField.active.background = null;
            SearchField.normal.textColor = Palette.TextPrimary;
            SearchField.focused.textColor = Palette.TextPrimary;

            Caption.wordWrap = true;
        }

        private static GUIStyle Build(int fontSize, FontStyle fontStyle, TextAnchor anchor)
        {
            return new GUIStyle
            {
                fontSize = fontSize,
                fontStyle = fontStyle,
                alignment = anchor,
                richText = false,
                clipping = TextClipping.Clip,
                normal = { textColor = Palette.TextPrimary, background = null },
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
            };
        }
    }
}
