using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class KeyBinder
    {
        public static bool Draw(Rect rect, string label, bool isCapturing)
        {
            var hovered = Interaction.Hovered(rect);
            var border = isCapturing ? Palette.Accent : hovered ? Palette.BorderStrong : Palette.Rule;
            var foreground = isCapturing ? Palette.OnAccent : Palette.TextPrimary;

            Painter.Panel(rect, isCapturing ? Palette.Accent : Color.clear, border, Metrics.ControlRadius);
            Painter.Label(rect, label, Skin.Centered, foreground);

            return Interaction.Clicked(rect);
        }
    }
}
