using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class SliderControl
    {
        private const float TrackHeight = 4f;
        private const float HandleWidth = 12f;
        private const float HandleHeight = 12f;

        public static bool Draw(Rect rect, float normalized, out float updated)
        {
            var controlId = GUIUtility.GetControlID(FocusType.Passive, rect);
            var trackRect = new Rect(
                rect.x + HandleWidth * 0.5f,
                rect.y + (rect.height - TrackHeight) * 0.5f,
                rect.width - HandleWidth,
                TrackHeight);

            var changed = false;
            updated = normalized;

            switch (Event.current.GetTypeForControl(controlId))
            {
                case EventType.MouseDown:
                    if (rect.Contains(Event.current.mousePosition))
                    {
                        GUIUtility.hotControl = controlId;
                        updated = ResolveValue(trackRect);
                        changed = true;
                        Event.current.Use();
                    }

                    break;

                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == controlId)
                    {
                        updated = ResolveValue(trackRect);
                        changed = true;
                        Event.current.Use();
                    }

                    break;

                case EventType.MouseUp:
                    if (GUIUtility.hotControl == controlId)
                    {
                        GUIUtility.hotControl = 0;
                        Event.current.Use();
                    }

                    break;
            }

            var display = Mathf.Clamp01(changed ? updated : normalized);
            var engaged = GUIUtility.hotControl == controlId || Interaction.Hovered(rect);

            Painter.ProgressTrack(
                trackRect,
                display,
                Palette.Control,
                engaged ? Palette.Accent : Palette.AccentMuted,
                Metrics.PillRadius);

            var handleRect = new Rect(
                trackRect.x + trackRect.width * display - HandleWidth * 0.5f,
                rect.y + (rect.height - HandleHeight) * 0.5f,
                HandleWidth,
                HandleHeight);

            Painter.Fill(handleRect, engaged ? Palette.TextPrimary : Palette.TextSecondary, Metrics.PillRadius);

            return changed;

            float ResolveValue(Rect track)
            {
                return Mathf.Clamp01((Event.current.mousePosition.x - track.x) / Mathf.Max(1f, track.width));
            }
        }
    }
}
