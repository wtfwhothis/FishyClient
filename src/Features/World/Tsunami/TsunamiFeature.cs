using FishyClient.Core;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.World.Tsunami
{
    public sealed class TsunamiFeature : Feature
    {
        private static readonly int WaveHeight1Id = Shader.PropertyToID("_Wave_Height_1");

        private static readonly int WaveHeight2Id = Shader.PropertyToID("_Wave_Height_2");

        private static readonly AccessTools.FieldRef<WaterManager> ManagerInstance =
            AccessTools.StaticFieldRefAccess<WaterManager>(AccessTools.Field(typeof(WaterManager), "_instance"));

        private static readonly AccessTools.FieldRef<WaterManager, Material> WaterMaterial =
            AccessTools.FieldRefAccess<WaterManager, Material>("_waterMat");

        private static readonly AccessTools.FieldRef<float> SimulatedHeight1 =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(WaterManager), "_waveHeight1"));

        private static readonly AccessTools.FieldRef<float> SimulatedHeight2 =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(WaterManager), "_waveHeight2"));

        private static readonly AccessTools.FieldRef<float> ModelScale =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(WaterManager), "_modelScale"));

        private Material _capturedMaterial;
        private float _defaultHeight1;
        private float _defaultHeight2;

        public TsunamiFeature()
        {
            WaveHeight = Register(new FloatOption("waveHeight", 4f, 0f, 25f));
            WaveHeight.Suffix = "m";
            VisualOnly = Register(new BoolOption("visualOnly", true));
        }

        public override string Id => "tsunami";

        public override FeatureCategory Category => FeatureCategory.World;

        public FloatOption WaveHeight { get; }

        public BoolOption VisualOnly { get; }

        public override void Tick()
        {
            if (!IsActive || !TryResolveMaterial(out var material))
            {
                return;
            }

            var scale = ModelScale();
            var crest = scale > 0f ? WaveHeight.Value / scale : WaveHeight.Value;
            var span = _defaultHeight1 + _defaultHeight2;
            var share = span > 0f ? _defaultHeight1 / span : 0.5f;

            var height1 = crest * share;
            var height2 = crest - height1;

            material.SetFloat(WaveHeight1Id, height1);
            material.SetFloat(WaveHeight2Id, height2);

            SimulatedHeight1() = VisualOnly.Value ? _defaultHeight1 : height1;
            SimulatedHeight2() = VisualOnly.Value ? _defaultHeight2 : height2;
        }

        protected override void OnDeactivated()
        {
            if (!(bool)_capturedMaterial)
            {
                return;
            }

            _capturedMaterial.SetFloat(WaveHeight1Id, _defaultHeight1);
            _capturedMaterial.SetFloat(WaveHeight2Id, _defaultHeight2);
            SimulatedHeight1() = _defaultHeight1;
            SimulatedHeight2() = _defaultHeight2;
        }

        private bool TryResolveMaterial(out Material material)
        {
            var manager = ManagerInstance();
            material = (bool)manager ? WaterMaterial(manager) : null;

            if (!(bool)material)
            {
                return false;
            }

            if (_capturedMaterial != material)
            {
                _capturedMaterial = material;
                _defaultHeight1 = material.GetFloat(WaveHeight1Id);
                _defaultHeight2 = material.GetFloat(WaveHeight2Id);
            }

            return true;
        }
    }
}
