using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.RainbowLocal
{
    internal static class RainbowItems
    {
        private static readonly AccessTools.FieldRef<Item, List<Renderer>> SkinRenderers =
            AccessTools.FieldRefAccess<Item, List<Renderer>>("_skinRenderers");

        internal static void Paint(Renderer renderer)
        {
            var material = renderer.material;
            material.SetInt(ShaderManager.UseSkinID, 1);
            material.SetInt(ShaderManager.RainbowSkinID, 1);
        }

        internal static void Sweep(bool rainbow)
        {
            foreach (var item in ItemManager.Items.Values)
            {
                if (!(bool)item)
                {
                    continue;
                }

                var renderers = SkinRenderers(item);
                if (renderers == null)
                {
                    continue;
                }

                if (rainbow)
                {
                    PaintAll(renderers);
                    continue;
                }

                RestoreAll(renderers, ResolveSkin(item));
            }
        }

        private static void PaintAll(List<Renderer> renderers)
        {
            for (var index = 0; index < renderers.Count; index++)
            {
                var renderer = renderers[index];
                if ((bool)renderer)
                {
                    Paint(renderer);
                }
            }
        }

        private static void RestoreAll(List<Renderer> renderers, ItemSkin skin)
        {
            for (var index = 0; index < renderers.Count; index++)
            {
                var renderer = renderers[index];
                if ((bool)renderer)
                {
                    ShaderManager.ApplyItemSkin(skin, renderer);
                }
            }
        }

        private static ItemSkin ResolveSkin(Item item)
        {
            if (!(bool)item.SkinPreset)
            {
                return default(ItemSkin);
            }

            var skins = item.SkinPreset.Skins;
            return skins.Count == 0
                ? default(ItemSkin)
                : skins[Mathf.Clamp(item.CurSkin, 0, skins.Count - 1)];
        }
    }
}
