using FishyClient.Core;
using FishyClient.Options;

namespace FishyClient.Features.Fun.BossControl
{
    public sealed class BossControlFeature : Feature
    {
        public BossControlFeature()
        {
            ImmortalBoss = Register(new BoolOption("immortalBoss"));
            HealthMultiplier = Register(new FloatOption("healthMultiplier", 1f, 0.1f, 10f));
            HealthMultiplier.Suffix = "x";
        }

        public override string Id => "bossControl";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override FeatureScope Scope => FeatureScope.Host;

        public BoolOption ImmortalBoss { get; }

        public FloatOption HealthMultiplier { get; }

        public override void OnInitialized()
        {
            ImmortalBoss.Changed += HandleImmortalBossChanged;
        }

        protected override void OnActivated()
        {
            ApplyImmortality(ImmortalBoss.Value);
        }

        protected override void OnDeactivated()
        {
            if (ImmortalBoss.Value)
            {
                ApplyImmortality(false);
            }
        }

        private void HandleImmortalBossChanged()
        {
            if (IsActive)
            {
                ApplyImmortality(ImmortalBoss.Value);
            }
        }

        private void ApplyImmortality(bool immortal)
        {
            if (GameState.IsHost)
            {
                BossManager.ToggleImmortal(immortal);
            }
        }
    }
}
