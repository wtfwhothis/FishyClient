using System.Collections.Generic;
using FishyClient.Core;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace FishyClient.Features.Visuals.Nametags
{
    internal static class NametagStyler
    {
        private static readonly AccessTools.FieldRef<OtherPlayer, TextMeshProUGUI> NameText =
            AccessTools.FieldRefAccess<OtherPlayer, TextMeshProUGUI>("_nameText");

        private static readonly List<Entry> Tracked = new List<Entry>();

        public static void Refresh(NametagsFeature feature)
        {
            Prune();

            var hasColour = feature.TryResolveColour(out var colour);
            var scale = feature.Scale.Value;
            var players = GameState.Players;
            var local = GameState.LocalPlayer;

            for (var index = 0; index < players.Count; index++)
            {
                var player = players[index];
                if (!(bool)player || player == local)
                {
                    continue;
                }

                Apply(EntryFor(player.Other), hasColour, colour, scale);
            }
        }

        public static void RefreshFor(NametagsFeature feature, OtherPlayer other)
        {
            Prune();

            var hasColour = feature.TryResolveColour(out var colour);
            Apply(EntryFor(other), hasColour, colour, feature.Scale.Value);
        }

        public static void Restore()
        {
            Prune();

            for (var index = 0; index < Tracked.Count; index++)
            {
                var entry = Tracked[index];
                entry.Text.color = entry.Colour;
                entry.Text.rectTransform.localScale = entry.Scale;
            }

            Tracked.Clear();
        }

        private static void Apply(Entry entry, bool hasColour, Color colour, float scale)
        {
            if (entry == null)
            {
                return;
            }

            entry.Text.color = hasColour ? colour : entry.Colour;
            entry.Text.rectTransform.localScale = entry.Scale * scale;
        }

        private static Entry EntryFor(OtherPlayer other)
        {
            var text = (bool)other ? NameText(other) : null;
            if (!(bool)text)
            {
                return null;
            }

            for (var index = 0; index < Tracked.Count; index++)
            {
                if (Tracked[index].Text == text)
                {
                    return Tracked[index];
                }
            }

            var entry = new Entry(text);
            Tracked.Add(entry);
            return entry;
        }

        private static void Prune()
        {
            for (var index = Tracked.Count - 1; index >= 0; index--)
            {
                if (!(bool)Tracked[index].Text)
                {
                    Tracked.RemoveAt(index);
                }
            }
        }

        private sealed class Entry
        {
            public Entry(TextMeshProUGUI text)
            {
                Text = text;
                Colour = text.color;
                Scale = text.rectTransform.localScale;
            }

            public TextMeshProUGUI Text { get; }

            public Color Colour { get; }

            public Vector3 Scale { get; }
        }
    }
}
