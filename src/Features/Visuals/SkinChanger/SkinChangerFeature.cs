using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Visuals.SkinChanger
{
    public sealed class SkinChangerFeature : Feature
    {
        private const byte BoatSkinOwner = byte.MaxValue;

        private readonly List<string> _skinNames = new List<string>();
        private Item _listedItem;

        public SkinChangerFeature()
            : base(true)
        {
            Skin = Register(new DynamicChoiceOption("skin", CurrentSkinNames));
            ApplyToHeld = Register(new CommandOption("applyToHeld", ExecuteApplyToHeld));
            ApplyToBoat = Register(new CommandOption("applyToBoat", ExecuteApplyToBoat));
            UnlockAllLocally = Register(new CommandOption("unlockAllLocally", ExecuteUnlockAllLocally));

            ApplyToHeld.EnabledWhen = () => IsActive && GameState.IsInGame;
            ApplyToBoat.EnabledWhen = () => IsActive && GameState.IsInGame;
            UnlockAllLocally.EnabledWhen = () => IsActive;
        }

        public override string Id => "skinChanger";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Skin { get; }

        public CommandOption ApplyToHeld { get; }

        public CommandOption ApplyToBoat { get; }

        public CommandOption UnlockAllLocally { get; }

        private IReadOnlyList<string> CurrentSkinNames()
        {
            var held = ResolveHeldItem();
            if (ReferenceEquals(held, _listedItem))
            {
                return _skinNames;
            }

            _listedItem = held;
            _skinNames.Clear();

            if (held == null || !(bool)held.SkinPreset)
            {
                return _skinNames;
            }

            var skins = held.SkinPreset.Skins;
            for (var index = 0; index < skins.Count; index++)
            {
                _skinNames.Add(SkinLabel(skins[index].Name, index));
            }

            return _skinNames;
        }

        private void ExecuteApplyToHeld()
        {
            if (!TryGetServer(out var server))
            {
                return;
            }

            var held = ResolveHeldItem();
            if (held == null)
            {
                Notifier.Push(Strings.Get("notify.noHeldItem"), NotificationKind.Warning);
                return;
            }

            var names = CurrentSkinNames();
            if (names.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noSkins"), NotificationKind.Warning);
                return;
            }

            var index = Skin.Index;
            if (held.CurSkin != index)
            {
                server.SetItemSkin(held, (byte)index);
            }

            Notifier.Push(Strings.Format("notify.skinApplied", names[index]), NotificationKind.Success);
        }

        private void ExecuteApplyToBoat()
        {
            if (!TryGetServer(out var server))
            {
                return;
            }

            var boat = BoatManager.Boat;
            if (!(bool)boat || !(bool)boat.SkinPreset)
            {
                Notifier.Push(Strings.Get("notify.noSkins"), NotificationKind.Warning);
                return;
            }

            var skins = boat.SkinPreset.Skins;
            if (skins.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noSkins"), NotificationKind.Warning);
                return;
            }

            var index = Mathf.Clamp(MatchBoatSkin(skins), 0, skins.Count - 1);
            if (boat.CurSkin != index)
            {
                server.SetBoatSkin((byte)index);
            }

            Notifier.Push(
                Strings.Format("notify.skinApplied", SkinLabel(skins[index].Name, index)),
                NotificationKind.Success);
        }

        private int MatchBoatSkin(IReadOnlyList<ItemSkin> skins)
        {
            var selected = Skin.SelectedLabel;
            if (string.IsNullOrEmpty(selected))
            {
                return Skin.Index;
            }

            for (var index = 0; index < skins.Count; index++)
            {
                if (skins[index].Name == selected)
                {
                    return index;
                }
            }

            return Skin.Index;
        }

        private void ExecuteUnlockAllLocally()
        {
            var unlocked = 0;
            var catalogue = GameInfo.ItemWithSkinsforCommands;

            if (catalogue != null)
            {
                for (var index = 0; index < catalogue.Length; index++)
                {
                    var item = catalogue[index];
                    if (!(bool)item || !(bool)item.SkinPreset)
                    {
                        continue;
                    }

                    var skinCount = item.SkinPreset.Skins.Count;
                    for (var skin = 0; skin < skinCount; skin++)
                    {
                        SaveManager.UnlockSkin(item.ID, (byte)skin);
                        unlocked++;
                    }
                }
            }

            unlocked += UnlockBoatSkins();

            if (unlocked == 0)
            {
                Notifier.Push(Strings.Get("notify.noSkins"), NotificationKind.Warning);
                return;
            }

            SaveManager.SaveLocal();
            Notifier.Push(Strings.Format("notify.skinsUnlocked", unlocked), NotificationKind.Success);
        }

        private static int UnlockBoatSkins()
        {
            var boat = BoatManager.Boat;
            if (!(bool)boat || !(bool)boat.SkinPreset)
            {
                return 0;
            }

            var skinCount = boat.SkinPreset.Skins.Count;
            for (var index = 0; index < skinCount; index++)
            {
                SaveManager.UnlockSkin(BoatSkinOwner, (byte)index);
            }

            return skinCount;
        }

        private static Item ResolveHeldItem()
        {
            var local = GameState.LocalPlayer;
            if (local == null || !(bool)local.Holding)
            {
                return null;
            }

            var held = local.Holding.HeldItem;
            return (bool)held ? held : null;
        }

        private static string SkinLabel(string name, int index)
        {
            return string.IsNullOrEmpty(name) ? index.ToString() : name;
        }

        private static bool TryGetServer(out Server server)
        {
            server = (bool)Server.Instance ? Server.Instance : null;
            if (server == null)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            return true;
        }
    }
}
