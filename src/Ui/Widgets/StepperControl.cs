using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class StepperControl
    {
        private const float ArrowWidth = 22f;

        public static int Draw(Rect rect, string label)
        {
            Painter.Panel(rect, Color.clear, Palette.Rule, Metrics.ControlRadius);

            var previousRect = new Rect(rect.x, rect.y, ArrowWidth, rect.height);
            var nextRect = new Rect(rect.xMax - ArrowWidth, rect.y, ArrowWidth, rect.height);
            var labelRect = new Rect(rect.x + ArrowWidth, rect.y, rect.width - ArrowWidth * 2f, rect.height);

            DrawArrow(previousRect, "<");
            DrawArrow(nextRect, ">");
            Painter.Label(labelRect, label, Skin.Centered, Palette.TextPrimary);

            if (Interaction.Clicked(previousRect))
            {
                return -1;
            }

            return Interaction.Clicked(nextRect) ? 1 : 0;
        }

        private static void DrawArrow(Rect rect, string glyph)
        {
            var hovered = Interaction.Hovered(rect);
            Painter.Label(rect, glyph, Skin.Centered, hovered ? Palette.Accent : Palette.TextMuted);
        }
    }
}
