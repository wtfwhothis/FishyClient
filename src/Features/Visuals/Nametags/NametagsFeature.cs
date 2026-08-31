using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Visuals.Nametags
{
    public sealed class NametagsFeature : Feature
    {
        public NametagsFeature()
        {
            Colour = Register(new TextOption("colour"));
            Colour.Placeholder = "22D3EE";

            Scale = Register(new FloatOption("scale", 1f, 0.5f, 3f));
            Scale.Suffix = "x";
        }

        public override string Id => "nametags";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public TextOption Colour { get; }

        public FloatOption Scale { get; }

        public bool TryResolveColour(out Color colour)
        {
            colour = Color.white;

            var candidate = Colour.Value.Trim();
            if (candidate.Length == 0)
            {
                return false;
            }

            if (candidate[0] != '#')
            {
                candidate = "#" + candidate;
            }

            return ColorUtility.TryParseHtmlString(candidate, out colour);
        }

        public override void Tick()
        {
            if (!IsActive)
            {
                return;
            }

            NametagStyler.Refresh(this);
        }

        protected override void OnDeactivated()
        {
            NametagStyler.Restore();
        }
    }
}
