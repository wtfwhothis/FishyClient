using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Player.WeaponUpgrades
{
    public sealed class WeaponUpgradesFeature : Feature
    {
        private const int MaxUpgradeAttempts = 32;

        private readonly List<string> _attachmentLabels = new List<string>();
        private readonly List<byte> _attachmentIndices = new List<byte>();
        private Weapon _cachedWeapon;

        public WeaponUpgradesFeature()
            : base(true)
        {
            MaxBulletUpgrade = Register(new CommandOption("maxBulletUpgrade", ExecuteMaxBulletUpgrade));
            MaxSharpness = Register(new CommandOption("maxSharpness", ExecuteMaxSharpness));
            Attachment = Register(new DynamicChoiceOption("attachment", ResolveAttachmentLabels));
            GiveAttachment = Register(new CommandOption("giveAttachment", ExecuteGiveAttachment));

            MaxBulletUpgrade.EnabledWhen = () => IsActive;
            MaxSharpness.EnabledWhen = () => IsActive;
            GiveAttachment.EnabledWhen = () => IsActive;
        }

        public override string Id => "weaponUpgrades";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override bool IsToggleable => false;

        public CommandOption MaxBulletUpgrade { get; }

        public CommandOption MaxSharpness { get; }

        public DynamicChoiceOption Attachment { get; }

        public CommandOption GiveAttachment { get; }

        private void ExecuteMaxBulletUpgrade()
        {
            if (!(bool)Server.Instance || !TryGetHeldWeapon(out var weapon))
            {
                Notifier.Push(Strings.Get("notify.noWeaponHeld"), NotificationKind.Warning);
                return;
            }

            for (var index = 0; index < MaxUpgradeAttempts; index++)
            {
                Server.Instance.BuyBulletUpgrade(weapon);
            }

            Notifier.Push(Strings.Get("notify.weaponMaxed"), NotificationKind.Success);
        }

        private void ExecuteMaxSharpness()
        {
            if (!(bool)Server.Instance || !TryGetHeldMelee(out var melee))
            {
                Notifier.Push(Strings.Get("notify.noMeleeHeld"), NotificationKind.Warning);
                return;
            }

            for (var index = 0; index < MaxUpgradeAttempts; index++)
            {
                Server.Instance.BuySharpnessUpgrade(melee);
            }

            Notifier.Push(Strings.Get("notify.meleeMaxed"), NotificationKind.Success);
        }

        private IReadOnlyList<string> ResolveAttachmentLabels()
        {
            TryGetHeldWeapon(out var weapon);
            if (weapon != _cachedWeapon)
            {
                RebuildAttachments(weapon);
            }

            return _attachmentLabels;
        }

        private void RebuildAttachments(Weapon weapon)
        {
            _cachedWeapon = weapon;
            _attachmentLabels.Clear();
            _attachmentIndices.Clear();

            if (weapon == null)
            {
                return;
            }

            var catalogue = GameInfo.AllAttachments;
            for (var index = 0; index < catalogue.Count; index++)
            {
                var info = catalogue[index];
                if (!(bool)info || !weapon.Attachments.CanAttach(info))
                {
                    continue;
                }

                _attachmentLabels.Add(info.NameLocalized);
                _attachmentIndices.Add((byte)index);
            }
        }

        private void ExecuteGiveAttachment()
        {
            if (!(bool)Server.Instance || !TryGetHeldWeapon(out var weapon))
            {
                Notifier.Push(Strings.Get("notify.noWeaponHeld"), NotificationKind.Warning);
                return;
            }

            ResolveAttachmentLabels();
            if (_attachmentIndices.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.attachmentsUnavailable"), NotificationKind.Warning);
                return;
            }

            var selected = Mathf.Clamp(Attachment.Index, 0, _attachmentIndices.Count - 1);
            Server.Instance.BuyAttachment(weapon, _attachmentIndices[selected]);

            Notifier.Push(Strings.Format("notify.attachmentGiven", _attachmentLabels[selected]), NotificationKind.Success);
        }

        private static bool TryGetHeldWeapon(out Weapon weapon)
        {
            weapon = GameState.TryGetLocalPlayer(out var local) ? local.Holding.HeldItem as Weapon : null;
            return weapon != null;
        }

        private static bool TryGetHeldMelee(out Melee melee)
        {
            melee = GameState.TryGetLocalPlayer(out var local) ? local.Holding.HeldItem as Melee : null;
            return melee != null;
        }
    }
}
