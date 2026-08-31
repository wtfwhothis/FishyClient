using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.WorldGraffiti
{
    public sealed class WorldGraffitiFeature : Feature
    {
        private const float AimRange = 250f;

        private readonly ReflectedNameCatalogue _decals =
            new ReflectedNameCatalogue(AccessTools.Field(typeof(DecalManager), "_decals"));

        private readonly ReflectedNameCatalogue _effects =
            new ReflectedNameCatalogue(AccessTools.Field(typeof(VFXManager), "_allVfx"));

        public WorldGraffitiFeature()
            : base(true)
        {
            Decal = Register(new DynamicChoiceOption("decal", _decals.Names));
            Effect = Register(new DynamicChoiceOption("effect", _effects.Names));

            Scale = Register(new FloatOption("scale", 1f, 0.2f, 5f));
            Scale.Suffix = "x";

            PlaceDecal = Register(new CommandOption("placeDecal", ExecutePlaceDecal));
            PlayEffect = Register(new CommandOption("playEffect", ExecutePlayEffect));

            PlaceDecal.EnabledWhen = () => GameState.IsInGame && Decal.Count > 0;
            PlayEffect.EnabledWhen = () => GameState.IsInGame && Effect.Count > 0;
        }

        public override string Id => "worldGraffiti";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Decal { get; }

        public DynamicChoiceOption Effect { get; }

        public FloatOption Scale { get; }

        public CommandOption PlaceDecal { get; }

        public CommandOption PlayEffect { get; }

        private static bool TryResolveSurface(out Vector3 point, out Vector3 normal)
        {
            point = Vector3.zero;
            normal = Vector3.up;

            var camera = GameState.ActiveCamera;
            if ((bool)camera && Physics.Raycast(
                    camera.transform.position,
                    camera.transform.forward,
                    out var hit,
                    AimRange,
                    GameInfo.LevelLayer))
            {
                point = hit.point;
                normal = hit.normal;
                return true;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            point = local.Transform.position;
            return true;
        }

        private void ExecutePlaceDecal()
        {
            var decalName = Decal.SelectedLabel;
            if (string.IsNullOrEmpty(decalName))
            {
                Notifier.Push(Strings.Get("notify.noDecals"), NotificationKind.Warning);
                return;
            }

            if (!TryResolveSurface(out var point, out var normal))
            {
                return;
            }

            DecalManager.SpawnDecal(decalName, point, normal, Scale.Value);
            Notifier.Push(Strings.Format("notify.decalPlaced", decalName), NotificationKind.Success);
        }

        private void ExecutePlayEffect()
        {
            var effectName = Effect.SelectedLabel;
            if (string.IsNullOrEmpty(effectName))
            {
                Notifier.Push(Strings.Get("notify.noEffects"), NotificationKind.Warning);
                return;
            }

            if (!TryResolveSurface(out var point, out var normal))
            {
                return;
            }

            VFXManager.Play(effectName, point, normal);
            Notifier.Push(Strings.Format("notify.effectPlayed", effectName), NotificationKind.Success);
        }
    }
}
