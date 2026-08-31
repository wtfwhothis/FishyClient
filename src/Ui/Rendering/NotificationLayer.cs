using FishyClient.Core;
using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Rendering
{
    public static class NotificationLayer
    {
        private const float Width = 250f;
        private const float Height = 34f;
        private const float Margin = 20f;

        public static void Draw(float scale)
        {
            var items = Notifier.Items;
            if (items.Count == 0)
            {
                return;
            }

            var cursor = Margin;

            for (var index = 0; index < items.Count; index++)
            {
                var notification = items[index];
                var progress = notification.ElapsedFraction;
                var opacity = Mathf.Clamp01(Mathf.Min(progress * 9f, (1f - progress) * 6f));
                if (opacity <= 0.01f)
                {
                    continue;
                }

                var slide = (1f - Mathf.Clamp01(progress * 9f)) * 16f;
                var rect = new Rect(
                    Screen.width - Width * scale - Margin + slide,
                    cursor,
                    Width * scale,
                    Height * scale);

                DrawEntry(rect, notification, opacity);
                cursor += rect.height + 6f;
            }
        }

        private static void DrawEntry(Rect rect, Notification notification, float opacity)
        {
            var accent = Resolve(notification.Kind);

            Painter.Panel(
                rect,
                Palette.Fade(Palette.Panel, opacity),
                Palette.Fade(Palette.Rule, opacity),
                Metrics.CardRadius);

            Painter.Fill(new Rect(rect.x, rect.y, Metrics.TickWidth, rect.height), Palette.Fade(accent, opacity));

            var labelRect = new Rect(rect.x + 14f, rect.y, rect.width - 24f, rect.height);
            Painter.Label(labelRect, notification.Message, Skin.Body, Palette.Fade(Palette.TextPrimary, opacity));
        }

        private static Color Resolve(NotificationKind kind)
        {
            switch (kind)
            {
                case NotificationKind.Success:
                    return Palette.Success;
                case NotificationKind.Warning:
                    return Palette.Warning;
                default:
                    return Palette.Accent;
            }
        }
    }
}
