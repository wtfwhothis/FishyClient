using System;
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
    public sealed class Sidebar
    {
        private const float BrandInset = 20f;

        private readonly List<Entry> _entries;

        public Sidebar()
        {
            _entries = Enum.GetValues(typeof(FeatureCategory))
                .Cast<FeatureCategory>()
                .Select(category => new Entry(category))
                .ToList();
        }

        public FeatureCategory Selected { get; private set; } = FeatureCategory.Player;

        public void Tick(float delta)
        {
            foreach (var entry in _entries)
            {
                entry.Active.Target = entry.Category == Selected ? 1f : 0f;
                entry.Active.Tick(delta);
                entry.Hover.Tick(delta);
            }
        }

        public void Draw(Rect rect)
        {
            Painter.Fill(rect, Palette.Sidebar);
            Painter.Fill(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), Palette.Rule);

            DrawBrand(new Rect(rect.x, rect.y, rect.width, Metrics.HeaderHeight));

            var cursor = rect.y + Metrics.HeaderHeight + 10f;
            foreach (var entry in _entries)
            {
                DrawEntry(new Rect(rect.x, cursor, rect.width - 1f, Metrics.CategoryRowHeight), entry);
                cursor += Metrics.CategoryRowHeight;
            }
        }

        private static void DrawBrand(Rect rect)
        {
            var titleRect = new Rect(rect.x + BrandInset, rect.y + 22f, rect.width - BrandInset, 22f);
            var taglineRect = new Rect(rect.x + BrandInset, rect.y + 41f, rect.width - BrandInset, 14f);

            Painter.Label(titleRect, Strings.Get("ui.title").ToUpperInvariant(), Skin.Title, Palette.TextPrimary);
            Painter.Label(taglineRect, Strings.Get("ui.tagline"), Skin.Tagline, Palette.TextMuted);

            Painter.Fill(new Rect(rect.x + BrandInset, rect.yMax - 1f, rect.width - BrandInset * 2f, 1f), Palette.Rule);
        }

        private void DrawEntry(Rect rect, Entry entry)
        {
            entry.Hover.Target = Interaction.Hovered(rect) ? 1f : 0f;

            var emphasis = Mathf.Max(entry.Active.Current, entry.Hover.Current * 0.55f);
            var labelColor = Color.Lerp(Palette.TextSecondary, Palette.TextPrimary, emphasis);

            if (entry.Active.Current > 0.01f)
            {
                Painter.Fill(
                    new Rect(rect.x, rect.y + 7f, Metrics.TickWidth, rect.height - 14f),
                    Palette.Fade(Palette.Accent, entry.Active.Current));
            }

            var labelRect = new Rect(rect.x + BrandInset, rect.y, rect.width - BrandInset - 34f, rect.height);
            Painter.Label(
                labelRect,
                Strings.Get($"category.{Lowercase(entry.Category)}").ToUpperInvariant(),
                Skin.Badge,
                labelColor);

            var count = FeatureRegistry.InCategory(entry.Category)
                .Count(feature => feature.IsToggleable && feature.IsActive);
            if (count > 0)
            {
                var countRect = new Rect(rect.xMax - 30f, rect.y, 18f, rect.height);
                Painter.Label(countRect, count.ToString(), Skin.BadgeRight, Palette.Accent);
            }

            if (Interaction.Clicked(rect))
            {
                Selected = entry.Category;
            }
        }

        private static string Lowercase(FeatureCategory category)
        {
            var name = category.ToString();
            return char.ToLowerInvariant(name[0]) + name.Substring(1);
        }

        private sealed class Entry
        {
            public Entry(FeatureCategory category)
            {
                Category = category;
            }

            public FeatureCategory Category { get; }

            public AnimatedValue Hover { get; } = new AnimatedValue(0f, 20f);

            public AnimatedValue Active { get; } = new AnimatedValue(0f, 17f);
        }
    }
}
