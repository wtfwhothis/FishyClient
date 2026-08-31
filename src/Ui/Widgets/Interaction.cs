using UnityEngine;

namespace FishyClient.Ui.Widgets
{
    public static class Interaction
    {
        public static bool Clicked(Rect rect)
        {
            var current = Event.current;
            if (current.type != EventType.MouseDown || current.button != 0 || !rect.Contains(current.mousePosition))
            {
                return false;
            }

            current.Use();
            return true;
        }

        public static bool Hovered(Rect rect)
        {
            return rect.Contains(Event.current.mousePosition);
        }

        public static bool ScrolledOver(Rect rect, out float delta)
        {
            var current = Event.current;
            if (current.type != EventType.ScrollWheel || !rect.Contains(current.mousePosition))
            {
                delta = 0f;
                return false;
            }

            delta = current.delta.y;
            current.Use();
            return true;
        }
    }
}
