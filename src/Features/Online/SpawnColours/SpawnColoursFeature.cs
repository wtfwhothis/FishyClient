using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Online.SpawnColours
{
    public sealed class SpawnColoursFeature : Feature
    {
        public SpawnColoursFeature()
        {
            Randomise = Register(new BoolOption("randomise", true));

            SkinColour = Register(new TextOption("skinColour"));
            SkinColour.Placeholder = "E8A0C0";
            SkinColour.VisibleWhen = () => !Randomise.Value;

            OutfitColour = Register(new TextOption("outfitColour"));
            OutfitColour.Placeholder = "4CE8B0";
            OutfitColour.VisibleWhen = () => !Randomise.Value;
        }

        public override string Id => "spawnColours";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override FeatureScope Scope => FeatureScope.Host;

        public BoolOption Randomise { get; }

        public TextOption SkinColour { get; }

        public TextOption OutfitColour { get; }

        public void Rewrite(ref Vector3 skinColour, ref Vector3 outfitColour)
        {
            if (Randomise.Value)
            {
                skinColour = PaletteColour.Randomised();
                outfitColour = PaletteColour.Randomised();
                return;
            }

            skinColour = PaletteColour.FromHex(SkinColour.Value, skinColour);
            outfitColour = PaletteColour.FromHex(OutfitColour.Value, outfitColour);
        }
    }
}
