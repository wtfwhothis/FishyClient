using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Features.Visuals.CameraSway;
using FishyClient.Features.Visuals.DisableHeadBob;
using FishyClient.Features.Visuals.ScreenShake;
using FishyClient.Features.Visuals.DisableWaterSplash;
using FishyClient.Features.Visuals.SmoothCamera;
using FishyClient.Features.Visuals.SteadyTool;
using FishyClient.Features.World.DisableTreeSway;
using FishyClient.Features.World.FlattenWaves;

namespace FishyClient.Features.Visuals.ComfortPack
{
    public sealed class ComfortPackFeature : Feature
    {
        private readonly List<Feature> _members = new List<Feature>();

        private readonly Dictionary<Feature, bool> _previous = new Dictionary<Feature, bool>();

        public override string Id => "comfortPack";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public override void OnInitialized()
        {
            AddMember<DisableHeadBobFeature>();
            AddMember<DisableCameraSwayFeature>();
            AddMember<DisableScreenShakeFeature>();
            AddMember<SmoothCameraFeature>();
            AddMember<SteadyToolFeature>();
            AddMember<DisableWaterSplashFeature>();
            AddMember<FlattenWavesFeature>();
            AddMember<DisableTreeSwayFeature>();
        }

        protected override void OnActivated()
        {
            _previous.Clear();

            foreach (var member in _members)
            {
                _previous[member] = member.Enabled.Value;

                if (!member.Enabled.Value)
                {
                    member.Enabled.Value = true;
                }
            }
        }

        protected override void OnDeactivated()
        {
            foreach (var pair in _previous)
            {
                pair.Key.Enabled.Value = pair.Value;
            }

            _previous.Clear();
        }

        private void AddMember<T>()
            where T : Feature
        {
            var feature = FeatureRegistry.Resolve<T>();
            if (feature != null)
            {
                _members.Add(feature);
            }
        }
    }
}