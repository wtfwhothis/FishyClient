using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Player.ItemGiver
{
    public sealed class ItemGiverFeature : Feature
    {
        private const int HighestItemId = 255;
        private const int WeaponsFilterIndex = 1;
        private const float SpawnDistance = 1.6f;

        private readonly List<string> _labels = new List<string>();
        private readonly List<byte> _identifiers = new List<byte>();

        private int _builtFilter = -1;
        private int _lastAttemptFrame = -1;

        public ItemGiverFeature()
            : base(true)
        {
            Filter = Register(new ChoiceOption("filter", 0, "choice.itemFilter.all", "choice.itemFilter.weapons"));
            Selection = Register(new DynamicChoiceOption("item", ResolveLabels));
            GiveItem = Register(new CommandOption("giveItem", Execute));

            GiveItem.EnabledWhen = () => IsActive;
        }

        public override string Id => "itemGiver";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override bool IsToggleable => false;

        public ChoiceOption Filter { get; }

        public DynamicChoiceOption Selection { get; }

        public CommandOption GiveItem { get; }

        private IReadOnlyList<string> ResolveLabels()
        {
            if (_builtFilter == Filter.Index && _labels.Count > 0)
            {
                return _labels;
            }

            if (_lastAttemptFrame == Time.frameCount)
            {
                return _labels;
            }

            _lastAttemptFrame = Time.frameCount;
            Rebuild();
            return _labels;
        }

        private void Rebuild()
        {
            _builtFilter = Filter.Index;
            _labels.Clear();
            _identifiers.Clear();

            for (var id = 0; id <= HighestItemId; id++)
            {
                var prefab = GameInfo.IDToItem((byte)id);
                if (!(bool)prefab)
                {
                    continue;
                }

                if (Filter.Index == WeaponsFilterIndex && prefab.Type != ItemType.Weapon)
                {
                    continue;
                }

                _labels.Add(prefab.GetName());
                _identifiers.Add((byte)id);
            }
        }

        private void Execute()
        {
            if (!(bool)Server.Instance || !GameState.TryGetLocalPlayer(out var local) || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return;
            }

            ResolveLabels();
            if (_identifiers.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.catalogueEmpty"), NotificationKind.Warning);
                return;
            }

            var identifier = _identifiers[Mathf.Clamp(Selection.Index, 0, _identifiers.Count - 1)];
            var prefab = GameInfo.IDToItem(identifier);
            if (!(bool)prefab)
            {
                Notifier.Push(Strings.Get("notify.catalogueEmpty"), NotificationKind.Warning);
                return;
            }

            var camera = GameState.ActiveCamera;
            var origin = (bool)camera ? camera.transform : local.Transform;
            var position = origin.position + origin.forward * SpawnDistance;

            local.Hands.PrepareForPurchasedItem(identifier);
            Server.Instance.BuyItem(
                identifier,
                local,
                local.Holding.HeldItem,
                position,
                Quaternion.Euler(90f, 0f, 0f),
                true);

            Notifier.Push(Strings.Format("notify.itemGiven", prefab.GetName()), NotificationKind.Success);
        }
    }
}
