using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Widgets
{
    public sealed class ScrollPane
    {
        private const float WheelSpeed = 28f;

        private float _offset;
        private float _velocityTarget;

        public float Offset => _offset;

        public void Tick(float delta)
        {
            _offset = Mathf.Lerp(_offset, _velocityTarget, 1f - Mathf.Exp(-18f * delta));
        }

        public void HandleInput(Rect viewport, float contentHeight)
        {
            var maximum = Mathf.Max(0f, contentHeight - viewport.height);

            if (Interaction.ScrolledOver(viewport, out var wheel))
            {
                _velocityTarget = Mathf.Clamp(_velocityTarget + wheel * WheelSpeed, 0f, maximum);
            }

            _velocityTarget = Mathf.Clamp(_velocityTarget, 0f, maximum);
            _offset = Mathf.Clamp(_offset, 0f, maximum);
        }

        public void DrawScrollbar(Rect viewport, float contentHeight)
        {
            if (contentHeight <= viewport.height)
            {
                return;
            }

            var trackRect = new Rect(
                viewport.xMax - Metrics.ScrollbarWidth,
                viewport.y,
                Metrics.ScrollbarWidth,
                viewport.height);

            var visibleRatio = Mathf.Clamp01(viewport.height / contentHeight);
            var thumbHeight = Mathf.Max(36f, trackRect.height * visibleRatio);
            var maximum = Mathf.Max(1f, contentHeight - viewport.height);
            var progress = Mathf.Clamp01(_offset / maximum);
            var thumbRect = new Rect(
                trackRect.x,
                trackRect.y + (trackRect.height - thumbHeight) * progress,
                trackRect.width,
                thumbHeight);

            Painter.Fill(thumbRect, Palette.WithAlpha(Palette.TextMuted, 0.55f), Metrics.PillRadius);
        }

        public void Reset()
        {
            _offset = 0f;
            _velocityTarget = 0f;
        }
    }
}
