using System.Collections.Generic;
using System.IO;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FishyClient.Features.World.IslandWarp
{
    public sealed class IslandWarpFeature : Feature
    {
        private const int FirstIslandBuildIndex = 1;

        private readonly List<string> _labels = new List<string>();
        private int _labelledCount = -1;

        public IslandWarpFeature()
            : base(true)
        {
            Island = Register(new DynamicChoiceOption("island", CurrentIslandLabels));
            Warp = Register(new CommandOption("warp", ExecuteWarp));
            NextIsland = Register(new CommandOption("nextIsland", ExecuteNextIsland));
            UnlockAll = Register(new CommandOption("unlockAll", ExecuteUnlockAll));
        }

        public override string Id => "islandWarp";

        public override FeatureCategory Category => FeatureCategory.World;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Island { get; }

        public CommandOption Warp { get; }

        public CommandOption NextIsland { get; }

        public CommandOption UnlockAll { get; }

        private static int IslandCount => Mathf.Max(0, IslandManager.TotalIslands - 1);

        private static string IslandLabel(int index)
        {
            return Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(index + FirstIslandBuildIndex));
        }

        private static bool TryPrepare(out int count)
        {
            count = IslandCount;

            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return false;
            }

            if (count <= 0 || !(bool)OnlineIslandManager.Instance)
            {
                Notifier.Push(Strings.Get("notify.noIslands"), NotificationKind.Warning);
                return false;
            }

            return true;
        }

        private IReadOnlyList<string> CurrentIslandLabels()
        {
            var count = IslandCount;
            if (_labelledCount == count)
            {
                return _labels;
            }

            _labelledCount = count;
            _labels.Clear();
            for (var index = 0; index < count; index++)
            {
                _labels.Add(IslandLabel(index));
            }

            return _labels;
        }

        private void ExecuteWarp()
        {
            if (!TryPrepare(out var count))
            {
                return;
            }

            var index = Mathf.Clamp(Island.Index, 0, count - 1);
            OnlineIslandManager.TpToSpecificIsland((byte)index);
            Notifier.Push(Strings.Format("notify.islandWarped", IslandLabel(index)), NotificationKind.Success);
        }

        private void ExecuteNextIsland()
        {
            if (!TryPrepare(out _))
            {
                return;
            }

            OnlineIslandManager.TpToNextIsland();
            Notifier.Push(Strings.Get("notify.islandAdvanced"), NotificationKind.Success);
        }

        private void ExecuteUnlockAll()
        {
            if (!TryPrepare(out var count))
            {
                return;
            }

            OnlineIslandManager.Instance.UnlockIsland((byte)Mathf.Min(count, byte.MaxValue));
            Notifier.Push(Strings.Format("notify.islandsUnlocked", count), NotificationKind.Success);
        }
    }
}
