using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Fishing.LootControl
{
    public sealed class LootControlFeature : Feature
    {
        private const int GuaranteedChance = 100;

        public LootControlFeature()
        {
            ShinyChance = Register(new FloatOption("shinyChance", 25f, 0f, 100f) { Suffix = "%" });
            ForceShiny = Register(new BoolOption("forceShiny", false));
            ShinyChance.VisibleWhen = () => !ForceShiny.Value;
        }

        public override string Id => "lootControl";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public override FeatureScope Scope => FeatureScope.Host;

        public FloatOption ShinyChance { get; }

        public BoolOption ForceShiny { get; }

        public int RolledChancePercent => ForceShiny.Value
            ? GuaranteedChance
            : Mathf.RoundToInt(ShinyChance.Value);
    }
}
