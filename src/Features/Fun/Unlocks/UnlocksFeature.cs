using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Fun.Unlocks
{
    public sealed class UnlocksFeature : Feature
    {
        private const byte BoatSkinOwner = byte.MaxValue;

        public UnlocksFeature()
            : base(true)
        {
            UnlockSkins = Register(new CommandOption("unlockSkins", ExecuteUnlockSkins));
            LockSkins = Register(new CommandOption("lockSkins", ExecuteLockSkins));
            UnlockAchievements = Register(new CommandOption("unlockAchievements", ExecuteUnlockAchievements));
            CompleteJournal = Register(new CommandOption("completeJournal", ExecuteCompleteJournal));

            UnlockSkins.EnabledWhen = () => IsActive;
            LockSkins.EnabledWhen = () => IsActive;
            UnlockAchievements.EnabledWhen = () => IsActive;
            CompleteJournal.EnabledWhen = () => IsActive;
        }

        public override string Id => "unlocks";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public CommandOption UnlockSkins { get; }

        public CommandOption LockSkins { get; }

        public CommandOption UnlockAchievements { get; }

        public CommandOption CompleteJournal { get; }

        private void ExecuteUnlockSkins()
        {
            var catalogue = GameInfo.ItemWithSkinsforCommands;
            if (catalogue == null || catalogue.Length == 0)
            {
                Notifier.Push(Strings.Get("notify.unlockUnavailable"), NotificationKind.Warning);
                return;
            }

            SaveManager.LockAllSkins();

            var unlocked = 0;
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

            unlocked += UnlockBoatSkins();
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

        private void ExecuteLockSkins()
        {
            SaveManager.LockAllSkins();
            SaveManager.SaveLocal();
            Notifier.Push(Strings.Get("notify.skinsLocked"), NotificationKind.Info);
        }

        private void ExecuteUnlockAchievements()
        {
            AchievementManager.ToggleAllAchievements(true);
            Notifier.Push(Strings.Get("notify.achievementsUnlocked"), NotificationKind.Success);
        }

        private void ExecuteCompleteJournal()
        {
            GameInfo.ToggleAllCreaturesKilled(to: true, drip: false);
            GameInfo.ToggleAllCreaturesKilled(to: true, drip: true);
            Notifier.Push(Strings.Get("notify.journalCompleted"), NotificationKind.Success);
        }
    }
}
