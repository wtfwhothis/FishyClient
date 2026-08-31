using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class PushButton
    {
        public static bool Draw(Rect rect, string label, bool enabled = true, bool emphasized = true)
        {
            var hovered = enabled && Interaction.Hovered(rect);

            Color fill;
            Color border;
            Color foreground;

            if (!enabled)
            {
                fill = Color.clear;
                border = Palette.Fade(Palette.Rule, 0.5f);
                foreground = Palette.TextMuted;
            }
            else if (emphasized)
            {
                fill = hovered ? Palette.Accent : Color.clear;
                border = Palette.Accent;
                foreground = hovered ? Palette.OnAccent : Palette.Accent;
            }
            else
            {
                fill = hovered ? Palette.CardHover : Color.clear;
                border = Palette.Rule;
                foreground = hovered ? Palette.TextPrimary : Palette.TextSecondary;
            }

            Painter.Panel(rect, fill, border, Metrics.ControlRadius);
            Painter.Label(rect, label, Skin.Centered, foreground);

            return enabled && Interaction.Clicked(rect);
        }
    }
}
