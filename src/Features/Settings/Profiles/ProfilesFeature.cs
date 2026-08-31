using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using FishyClient.Persistence;
using UnityEngine;

namespace FishyClient.Features.Settings.Profiles
{
    public sealed class ProfilesFeature : Feature
    {
        private readonly List<string> _names = new List<string>();
        private int _lastRefreshFrame = -1;

        public ProfilesFeature()
            : base(true)
        {
            ProfileName = Register(new TextOption("profileName"));
            ProfileName.Placeholder = Strings.Get("profiles.placeholder");

            Saved = Register(new DynamicChoiceOption("saved", ResolveNames));
            Save = Register(new CommandOption("save", ExecuteSave));
            Load = Register(new CommandOption("load", ExecuteLoad));
            Delete = Register(new CommandOption("delete", ExecuteDelete));

            Save.EnabledWhen = () => ProfileStore.IsValidName(ProfileName.Value);
            Load.EnabledWhen = () => Saved.Count > 0;
            Delete.EnabledWhen = () => Saved.Count > 0;
        }

        public override string Id => "profiles";

        public override FeatureCategory Category => FeatureCategory.Settings;

        public override bool IsToggleable => false;

        public TextOption ProfileName { get; }

        public DynamicChoiceOption Saved { get; }

        public CommandOption Save { get; }

        public CommandOption Load { get; }

        public CommandOption Delete { get; }

        private IReadOnlyList<string> ResolveNames()
        {
            if (_lastRefreshFrame == Time.frameCount)
            {
                return _names;
            }

            _lastRefreshFrame = Time.frameCount;
            _names.Clear();
            _names.AddRange(ProfileStore.List());
            return _names;
        }

        private void ExecuteSave()
        {
            var name = ProfileName.Value.Trim();
            if (!ProfileStore.IsValidName(name))
            {
                Notifier.Push(Strings.Get("notify.profileNameInvalid"), NotificationKind.Warning);
                return;
            }

            ProfileStore.Save(name);
            _lastRefreshFrame = -1;
            Notifier.Push(Strings.Format("notify.profileSaved", name), NotificationKind.Success);
        }

        private void ExecuteLoad()
        {
            if (!TryGetSelected(out var name))
            {
                return;
            }

            if (ProfileStore.Load(name))
            {
                Notifier.Push(Strings.Format("notify.profileLoaded", name), NotificationKind.Success);
                return;
            }

            Notifier.Push(Strings.Get("notify.profileMissing"), NotificationKind.Warning);
        }

        private void ExecuteDelete()
        {
            if (!TryGetSelected(out var name))
            {
                return;
            }

            if (ProfileStore.Delete(name))
            {
                _lastRefreshFrame = -1;
                Notifier.Push(Strings.Format("notify.profileDeleted", name), NotificationKind.Info);
                return;
            }

            Notifier.Push(Strings.Get("notify.profileMissing"), NotificationKind.Warning);
        }

        private bool TryGetSelected(out string name)
        {
            ResolveNames();
            if (_names.Count == 0)
            {
                name = string.Empty;
                Notifier.Push(Strings.Get("notify.profileMissing"), NotificationKind.Warning);
                return false;
            }

            name = _names[Mathf.Clamp(Saved.Index, 0, _names.Count - 1)];
            return true;
        }
    }
}
