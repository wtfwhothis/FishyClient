using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.World.MatchSettings
{
    public sealed class MatchSettingsFeature : Feature
    {
        private ServerSettings _appliedTo;

        public MatchSettingsFeature()
        {
            FriendlyFire = Register(new BoolOption("friendlyFire", false));
            OneShot = Register(new BoolOption("oneShot", false));
            DifficultyChoice = Register(new ChoiceOption(
                "difficulty",
                1,
                "choice.difficulty.easy",
                "choice.difficulty.normal",
                "choice.difficulty.hard"));
        }

        public override string Id => "matchSettings";

        public override FeatureCategory Category => FeatureCategory.World;

        public override FeatureScope Scope => FeatureScope.Host;

        public BoolOption FriendlyFire { get; }

        public BoolOption OneShot { get; }

        public ChoiceOption DifficultyChoice { get; }

        public override void OnInitialized()
        {
            FriendlyFire.Changed += Push;
            OneShot.Changed += Push;
            DifficultyChoice.Changed += Push;
        }

        public override void Tick()
        {
            var settings = ServerSettings.Instance;
            if (!IsActive || !(bool)settings)
            {
                _appliedTo = null;
                return;
            }

            if (_appliedTo != settings)
            {
                Push();
            }
        }

        protected override void OnActivated()
        {
            Push();
        }

        private void Push()
        {
            var settings = ServerSettings.Instance;
            if (!IsActive || !GameState.IsHost || !(bool)settings)
            {
                _appliedTo = null;
                return;
            }

            settings.ToggleFriendlyFire(FriendlyFire.Value);

            if (ServerSettings.OneShotEnabled != OneShot.Value)
            {
                settings.ToggleOneShot();
            }

            settings.SetDifficulty((Difficulty)DifficultyChoice.Index);
            _appliedTo = settings;
        }
    }
}
