using FishyClient.Ui.Animation;
using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class ToggleSwitch
    {
        public static bool Draw(Rect rect, AnimatedValue knob, bool dimmed = false)
        {
            var progress = Easing.InOutQuad(knob.Current);
            var track = Color.Lerp(Palette.Control, Palette.Accent, progress);
            var knobColor = Color.Lerp(Palette.TextSecondary, Palette.TextPrimary, progress);

            if (dimmed)
            {
                track = Palette.Fade(track, 0.45f);
                knobColor = Palette.Fade(knobColor, 0.55f);
            }

            Painter.Fill(rect, track, Metrics.PillRadius);

            const float inset = 3f;
            var knobWidth = rect.height - inset * 2f;
            var travel = rect.width - knobWidth - inset * 2f;
            var knobRect = new Rect(rect.x + inset + travel * progress, rect.y + inset, knobWidth, knobWidth);

            Painter.Fill(knobRect, knobColor, Metrics.PillRadius);

            return Interaction.Clicked(rect);
        }
    }
}
