using UnityEngine;

namespace FishyClient.Ui.Theme
{
    public static class Draw
    {
        public static float Alpha { get; set; } = 1f;

        public static void Fill(Rect rect, Color color, float radius = 0f)
        {
            color.a *= Alpha;
            if (color.a <= 0.002f)
            {
                return;
            }

            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);
        }

        public static void Panel(Rect rect, Color fill, Color border, float radius = 0f, float thickness = 1f)
        {
            Fill(Expand(rect, thickness), border, radius + thickness);
            Fill(rect, fill, radius);
        }

        public static void Shadow(Rect rect, float radius, int layers = 6, float spread = 4f)
        {
            for (var index = layers; index > 0; index--)
            {
                var grow = index * spread;
                var expanded = new Rect(
                    rect.x - grow,
                    rect.y - grow + grow * 0.4f,
                    rect.width + grow * 2f,
                    rect.height + grow * 2f);

                Fill(expanded, new Color(0f, 0f, 0f, 0.055f), radius + grow);
            }
        }

        public static void Label(Rect rect, string text, GUIStyle style, Color color)
        {
            color.a *= Alpha;
            if (color.a <= 0.002f)
            {
                return;
            }

            var previous = style.normal.textColor;
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
            style.normal.textColor = previous;
        }

        public static void ProgressTrack(Rect rect, float fill, Color trackColor, Color fillColor, float radius)
        {
            Fill(rect, trackColor, radius);
            if (fill <= 0.001f)
            {
                return;
            }

            var filled = new Rect(rect.x, rect.y, Mathf.Max(rect.height, rect.width * Mathf.Clamp01(fill)), rect.height);
            Fill(filled, fillColor, radius);
        }

        private static Rect Expand(Rect rect, float amount)
        {
            return new Rect(rect.x - amount, rect.y - amount, rect.width + amount * 2f, rect.height + amount * 2f);
        }
    }
}
