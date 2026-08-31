using System.Collections.Generic;
using System.Linq;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Features.Visuals.HudOverlay
{
    public sealed class HudOverlayFeature : Feature
    {
        private const float Margin = 18f;
        private const float LineHeight = 17f;
        private const float PanelWidth = 176f;
        private const float Padding = 10f;

        private readonly List<string> _lines = new List<string>();
        private int _lastRefreshFrame = -1;

        public HudOverlayFeature()
        {
            Corner = Register(new ChoiceOption(
                "corner",
                0,
                "choice.corner.topLeft",
                "choice.corner.topRight",
                "choice.corner.bottomLeft",
                "choice.corner.bottomRight"));

            HideWhenMenuOpen = Register(new BoolOption("hideWhenMenuOpen", true));
        }

        public override string Id => "hudOverlay";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public ChoiceOption Corner { get; }

        public BoolOption HideWhenMenuOpen { get; }

        public override void DrawOverlay()
        {
            if (HideWhenMenuOpen.Value && UiSettings.IsMenuOpen)
            {
                return;
            }

            Refresh();
            if (_lines.Count == 0)
            {
                return;
            }

            Skin.Ensure(UiSettings.Scale);

            var scale = UiSettings.Scale;
            var width = PanelWidth * scale;
            var height = (_lines.Count * LineHeight + Padding * 2f) * scale;
            var rect = ResolveRect(width, height);

            Painter.Fill(rect, Palette.Fade(Palette.Sidebar, 0.82f), Metrics.CardRadius);
            Painter.Fill(new Rect(rect.x, rect.y, Metrics.TickWidth, rect.height), Palette.Accent, Metrics.PillRadius);

            var cursor = rect.y + Padding * scale;
            for (var index = 0; index < _lines.Count; index++)
            {
                Painter.Label(
                    new Rect(rect.x + 14f * scale, cursor, width - 22f * scale, LineHeight * scale),
                    _lines[index],
                    Skin.Body,
                    Palette.TextPrimary);

                cursor += LineHeight * scale;
            }
        }

        private void Refresh()
        {
            if (_lastRefreshFrame == Time.frameCount)
            {
                return;
            }

            _lastRefreshFrame = Time.frameCount;
            _lines.Clear();

            foreach (var feature in FeatureRegistry.All.Where(candidate => candidate.IsToggleable && candidate.IsActive))
            {
                _lines.Add(Strings.Get(feature.NameKey));
            }
        }

        private Rect ResolveRect(float width, float height)
        {
            switch (Corner.Index)
            {
                case 1:
                    return new Rect(Screen.width - width - Margin, Margin, width, height);
                case 2:
                    return new Rect(Margin, Screen.height - height - Margin, width, height);
                case 3:
                    return new Rect(Screen.width - width - Margin, Screen.height - height - Margin, width, height);
                default:
                    return new Rect(Margin, Margin, width, height);
            }
        }
    }
}
