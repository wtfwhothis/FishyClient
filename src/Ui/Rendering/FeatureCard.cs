using System.Collections.Generic;
using System.Linq;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Ui.Animation;
using FishyClient.Ui.Theme;
using FishyClient.Ui.Widgets;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Ui.Rendering
{
    public sealed class FeatureCard
    {
        private const float TitleInset = 20f;
        private const float BadgeWidth = 58f;
        private const float BodyBottomPadding = 12f;

        private readonly Feature _feature;
        private readonly List<OptionRow> _rows;
        private readonly AnimatedValue _expansion = new AnimatedValue(0f, 17f);
        private readonly AnimatedValue _hover = new AnimatedValue(0f, 20f);
        private readonly AnimatedValue _knob = new AnimatedValue();

        private bool _isExpanded;
        private float _descriptionHeight;

        public FeatureCard(Feature feature)
        {
            _feature = feature;
            _rows = feature.Options
                .Where(option => option.Id != "enabled")
                .Select(option => new OptionRow(option))
                .ToList();

            _expansion.Snap(ShowsBody ? 1f : 0f);
        }

        public Feature Feature => _feature;

        public bool HasBody => _rows.Count > 0;

        public float Height => Metrics.CardHeaderHeight + BodyHeight * _expansion.Current;

        private bool ShowsBody => HasBody && (_isExpanded || !_feature.IsToggleable);

        private float BodyHeight
        {
            get
            {
                var visibleRows = _rows.Count(row => row.IsVisible);
                return _descriptionHeight
                       + visibleRows * (Metrics.OptionRowHeight + Metrics.OptionSpacing)
                       + BodyBottomPadding;
            }
        }

        public bool Matches(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return true;
            }

            return Strings.Get(_feature.NameKey).ToLowerInvariant().Contains(query)
                   || _feature.Id.ToLowerInvariant().Contains(query);
        }

        public void Tick(float delta)
        {
            _expansion.Target = ShowsBody ? 1f : 0f;
            _knob.Target = _feature.Enabled.Value ? 1f : 0f;

            _expansion.Tick(delta);
            _hover.Tick(delta);
            _knob.Tick(delta);

            for (var index = 0; index < _rows.Count; index++)
            {
                _rows[index].Tick(delta);
            }
        }

        public void Measure(float width)
        {
            var description = Strings.Get(_feature.DescriptionKey);
            var textWidth = width - TitleInset - Metrics.CardPadding;
            _descriptionHeight = Skin.Caption.CalcHeight(new GUIContent(description), textWidth) + 10f;
        }

        public void Draw(Rect rect, IKeyCaptureHost captureHost)
        {
            var headerRect = new Rect(rect.x, rect.y, rect.width, Metrics.CardHeaderHeight);
            _hover.Target = Interaction.Hovered(rect) ? 1f : 0f;

            var surface = Color.Lerp(Palette.Panel, Palette.CardHover, _hover.Current * 0.7f);
            Painter.Fill(rect, surface, Metrics.CardRadius);

            DrawTick(rect);
            DrawHeader(headerRect);

            if (_expansion.Current > 0.01f)
            {
                DrawBody(rect, captureHost);
            }
        }

        private void DrawTick(Rect rect)
        {
            Color color;

            if (!_feature.IsToggleable)
            {
                color = _feature.IsSupported ? Palette.Accent : Palette.Warning;
            }
            else if (_feature.IsActive)
            {
                color = Palette.Accent;
            }
            else if (_feature.Enabled.Value)
            {
                color = Palette.Warning;
            }
            else
            {
                color = Palette.Rule;
            }

            var height = Metrics.CardHeaderHeight - 24f;
            Painter.Fill(
                new Rect(rect.x + 1f, rect.y + 12f, Metrics.TickWidth, height),
                color,
                Metrics.PillRadius);
        }

        private void DrawHeader(Rect rect)
        {
            var contentRight = rect.xMax - Metrics.CardPadding;

            if (_feature.IsToggleable)
            {
                var toggleRect = new Rect(
                    contentRight - Metrics.ToggleWidth,
                    rect.y + (rect.height - Metrics.ToggleHeight) * 0.5f,
                    Metrics.ToggleWidth,
                    Metrics.ToggleHeight);

                if (ToggleSwitch.Draw(toggleRect, _knob, !_feature.IsSupported))
                {
                    _feature.Enabled.Toggle();
                }

                contentRight = toggleRect.x - 10f;
            }

            var badgeRect = new Rect(contentRight - BadgeWidth, rect.y, BadgeWidth, rect.height);
            DrawBadge(badgeRect);

            var titleRect = new Rect(
                rect.x + TitleInset,
                rect.y,
                badgeRect.x - rect.x - TitleInset - 8f,
                rect.height);

            var titleColor = _feature.IsActive ? Palette.TextPrimary : Palette.TextSecondary;
            Painter.Label(titleRect, Strings.Get(_feature.NameKey), Skin.CardTitle, titleColor);

            if (_feature.IsToggleable && HasBody && Interaction.Clicked(rect))
            {
                _isExpanded = !_isExpanded;
            }
        }

        private void DrawBadge(Rect rect)
        {
            var isHostFeature = _feature.Scope == FeatureScope.Host;
            var color = isHostFeature
                ? _feature.IsSupported ? Palette.Success : Palette.Warning
                : Palette.TextMuted;

            var label = Strings.Get(isHostFeature ? "ui.badge.host" : "ui.badge.client");
            Painter.Label(rect, label, Skin.BadgeRight, color);
        }

        private void DrawBody(Rect rect, IKeyCaptureHost captureHost)
        {
            var bodyRect = new Rect(
                rect.x,
                rect.y + Metrics.CardHeaderHeight,
                rect.width,
                Mathf.Max(0f, rect.height - Metrics.CardHeaderHeight));

            GUI.BeginClip(bodyRect);

            var innerWidth = rect.width - TitleInset - Metrics.CardPadding;
            var cursor = 0f;

            Painter.Label(
                new Rect(TitleInset, cursor, innerWidth, _descriptionHeight),
                Strings.Get(_feature.DescriptionKey),
                Skin.Caption,
                Palette.TextSecondary);

            cursor += _descriptionHeight;

            var optionsTop = cursor;
            var rowWidth = rect.width - TitleInset - Metrics.NestIndent - Metrics.CardPadding;

            for (var index = 0; index < _rows.Count; index++)
            {
                if (!_rows[index].IsVisible)
                {
                    continue;
                }

                var rowRect = new Rect(
                    TitleInset + Metrics.NestIndent,
                    cursor,
                    rowWidth,
                    Metrics.OptionRowHeight);

                _rows[index].Draw(rowRect, captureHost);
                cursor += Metrics.OptionRowHeight + Metrics.OptionSpacing;
            }

            if (cursor > optionsTop)
            {
                Painter.Fill(
                    new Rect(TitleInset, optionsTop, 1f, cursor - optionsTop - Metrics.OptionSpacing),
                    Palette.Rule,
                    Metrics.PillRadius);
            }

            GUI.EndClip();
        }
    }
}
