using FishyClient.Core;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.RainbowLocal
{
    public sealed class RainbowLocalFeature : Feature
    {
        private const float PaletteRow = 0.73f;
        private const float PaletteDepth = 1f;
        private const float PartSpread = 0.12f;
        private const float SweepInterval = 0.5f;

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> LocalLeftHand =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_localLeftHand");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> LocalRightHand =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_localRightHand");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> Body =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_bodyRenderer");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> LeftHand =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_leftHand");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> RightHand =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_rightHand");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> Hat =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_hatRenderer");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> Outfit =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_outfitRenderer");

        private static readonly AccessTools.FieldRef<PlayerSkin, SkinnedMeshRenderer> Accessory =
            AccessTools.FieldRefAccess<PlayerSkin, SkinnedMeshRenderer>("_accessoryRenderer");

        private float _nextSweep;

        public RainbowLocalFeature()
        {
            Speed = Register(new FloatOption("speed", 1f, 0.1f, 5f));
            Speed.Suffix = "x";

            IncludeItems = Register(new BoolOption("includeItems"));
        }

        public override string Id => "rainbowLocal";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public FloatOption Speed { get; }

        public BoolOption IncludeItems { get; }

        public override void OnInitialized()
        {
            IncludeItems.Changed += HandleIncludeItemsChanged;
        }

        public override void Tick()
        {
            if (!IsActive)
            {
                return;
            }

            if (GameState.TryGetLocalPlayer(out var local))
            {
                PaintPlayer(local);
            }

            if (!IncludeItems.Value || Time.time < _nextSweep)
            {
                return;
            }

            _nextSweep = Time.time + SweepInterval;
            RainbowItems.Sweep(rainbow: true);
        }

        protected override void OnDeactivated()
        {
            RestorePlayer();

            if (IncludeItems.Value)
            {
                RainbowItems.Sweep(rainbow: false);
            }
        }

        private void HandleIncludeItemsChanged()
        {
            if (IncludeItems.Value)
            {
                _nextSweep = 0f;
                return;
            }

            if (IsActive)
            {
                RainbowItems.Sweep(rainbow: false);
            }
        }

        private void PaintPlayer(global::Player local)
        {
            var skin = local.Skin;
            if (!(bool)skin)
            {
                return;
            }

            var hue = Time.time * Speed.Value;
            var body = PaletteColor(hue);

            PaintSkin(LocalLeftHand(skin), body);
            PaintSkin(LocalRightHand(skin), body);
            PaintSkin(Body(skin), body);
            PaintSkin(LeftHand(skin), body);
            PaintSkin(RightHand(skin), body);
            PaintSkin(ResolveToolHands(local), body);

            PaintGarment(Hat(skin), body, hue, 1);
            PaintGarment(Outfit(skin), body, hue, 4);
            PaintGarment(Accessory(skin), body, hue, 7);
        }

        private static void RestorePlayer()
        {
            if (!GameState.TryGetLocalPlayer(out var local))
            {
                return;
            }

            var skin = local.Skin;
            if (!(bool)skin)
            {
                return;
            }

            var body = skin.SkinColor;

            PaintSkin(LocalLeftHand(skin), body);
            PaintSkin(LocalRightHand(skin), body);
            PaintSkin(Body(skin), body);
            PaintSkin(LeftHand(skin), body);
            PaintSkin(RightHand(skin), body);
            PaintSkin(ResolveToolHands(local), body);

            SetGarment(Hat(skin), body, skin.HatColor, skin.HatColor2, skin.HatColor3);
            SetGarment(Outfit(skin), body, skin.OutfitColor, skin.OutfitColor2, skin.OutfitColor3);
            SetGarment(Accessory(skin), body, skin.AccessoryColor, skin.AccessoryColor2, skin.AccessoryColor3);
        }

        private static Renderer ResolveToolHands(global::Player local)
        {
            var movement = local.ToolMovement;
            if (!(bool)movement)
            {
                return null;
            }

            var tool = movement.CurrentTool;
            return (bool)tool ? tool.HandsMesh : null;
        }

        private static void PaintSkin(Renderer renderer, Vector3 body)
        {
            if ((bool)renderer)
            {
                ShaderManager.SetPlayerColors(renderer, body);
            }
        }

        private static void PaintGarment(Renderer renderer, Vector3 body, float hue, int step)
        {
            SetGarment(
                renderer,
                body,
                PaletteColor(hue + step * PartSpread),
                PaletteColor(hue + (step + 1) * PartSpread),
                PaletteColor(hue + (step + 2) * PartSpread));
        }

        private static void SetGarment(Renderer renderer, Vector3 body, Vector3 primary, Vector3 second, Vector3 third)
        {
            if ((bool)renderer)
            {
                ShaderManager.SetPlayerColors(renderer, body, primary, second, third);
            }
        }

        private static Vector3 PaletteColor(float hue)
        {
            return new Vector3(Mathf.Repeat(hue, 1f), PaletteRow, PaletteDepth);
        }
    }
}
