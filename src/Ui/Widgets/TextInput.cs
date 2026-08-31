using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public static class TextInput
    {
        public static string Draw(Rect rect, string value, string placeholder, string controlName)
        {
            var focused = GUI.GetNameOfFocusedControl() == controlName;

            Painter.Fill(rect, Palette.Control, Metrics.ControlRadius);
            Painter.Fill(
                new Rect(rect.x, rect.yMax - 1f, rect.width, 1f),
                focused ? Palette.Accent : Palette.Rule);

            var fieldRect = new Rect(rect.x + 8f, rect.y, rect.width - 16f, rect.height);

            GUI.SetNextControlName(controlName);
            var updated = GUI.TextField(fieldRect, value, Skin.SearchField);

            if (string.IsNullOrEmpty(updated) && !focused && !string.IsNullOrEmpty(placeholder))
            {
                Painter.Label(fieldRect, placeholder, Skin.Body, Palette.TextMuted);
            }

            return updated;
        }
    }
}
