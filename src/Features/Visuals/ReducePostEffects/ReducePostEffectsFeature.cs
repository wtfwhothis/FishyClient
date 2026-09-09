using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace FishyClient.Features.Visuals.ReducePostEffects
{
    public sealed class ReducePostEffectsFeature : Feature
    {
        private const float ScanInterval = 1f;

        private readonly Dictionary<VolumeComponent, bool> _originals = new Dictionary<VolumeComponent, bool>();

        private float _nextScan;

        public ReducePostEffectsFeature()
        {
            DisableMotionBlur = Register(new BoolOption("disableMotionBlur", true));
            DisableChromaticAberration = Register(new BoolOption("disableChromaticAberration", true));
            DisableFilmGrain = Register(new BoolOption("disableFilmGrain", true));
            DisableDepthOfField = Register(new BoolOption("disableDepthOfField"));
            DisableVignette = Register(new BoolOption("disableVignette"));
        }

        public override string Id => "reducePostEffects";

        public override FeatureCategory Category => FeatureCategory.Visuals;

        public BoolOption DisableMotionBlur { get; }

        public BoolOption DisableChromaticAberration { get; }

        public BoolOption DisableFilmGrain { get; }

        public BoolOption DisableDepthOfField { get; }

        public BoolOption DisableVignette { get; }

        public override void Tick()
        {
            if (!IsActive || Time.time < _nextScan)
            {
                return;
            }

            _nextScan = Time.time + ScanInterval;

            foreach (var volume in Object.FindObjectsByType<Volume>())
            {
                if (volume == null || volume.profile == null)
                {
                    continue;
                }

                foreach (var component in volume.profile.components)
                {
                    if (component == null || !ShouldDisable(component))
                    {
                        continue;
                    }

                    if (!_originals.ContainsKey(component))
                    {
                        _originals.Add(component, component.active);
                    }

                    component.active = false;
                }
            }
        }

        protected override void OnDeactivated()
        {
            foreach (var pair in _originals)
            {
                if (pair.Key != null)
                {
                    pair.Key.active = pair.Value;
                }
            }

            _originals.Clear();
        }

        private bool ShouldDisable(VolumeComponent component)
        {
            switch (component)
            {
                case MotionBlur when DisableMotionBlur.Value:
                    return true;
                case ChromaticAberration when DisableChromaticAberration.Value:
                    return true;
                case FilmGrain when DisableFilmGrain.Value:
                    return true;
                case DepthOfField when DisableDepthOfField.Value:
                    return true;
                case Vignette when DisableVignette.Value:
                    return true;
                default:
                    return false;
            }
        }
    }
}