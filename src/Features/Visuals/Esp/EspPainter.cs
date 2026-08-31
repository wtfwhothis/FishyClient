using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Ui.Theme;
using UnityEngine;
using Painter = FishyClient.Ui.Theme.Draw;

namespace FishyClient.Features.Visuals.Esp
{
    public static class EspPainter
    {
        private const float BoxThickness = 1.4f;
        private const float TracerThickness = 1.1f;
        private const float CornerFraction = 0.2f;
        private const float LabelWidth = 220f;
        private const float LineHeight = 13f;
        private const float LabelGap = 4f;
        private const float SecondaryFade = 0.78f;
        private const float ShadowAlpha = 0.55f;

        public static void Draw(
            UnityEngine.Camera camera,
            Vector3 worldPosition,
            EspBoundsSource boundsSource,
            Color colour,
            List<string> lines,
            EspBoxMode boxMode,
            EspTracerMode tracerMode)
        {
            if (!TryProject(camera, worldPosition, out var anchor))
            {
                return;
            }

            var box = new Rect();
            var hasBox = false;

            if (boundsSource != null && (boxMode != EspBoxMode.Off || lines.Count > 0))
            {
                if (boundsSource.TryGetWorldBounds(out var bounds) && TryProjectBounds(camera, bounds, out var projected))
                {
                    box = projected;
                    hasBox = true;
                }
            }

            var scale = UiSettings.Scale;

            if (hasBox && boxMode != EspBoxMode.Off)
            {
                var thickness = Mathf.Max(1f, BoxThickness * scale);
                if (boxMode == EspBoxMode.Corners)
                {
                    DrawCorners(box, colour, thickness);
                }
                else
                {
                    DrawEdges(box, colour, thickness);
                }
            }

            if (tracerMode != EspTracerMode.Off)
            {
                var landing = hasBox ? new Vector2(box.center.x, box.yMax) : anchor;
                DrawLine(ResolveTracerOrigin(tracerMode), landing, colour, Mathf.Max(1f, TracerThickness * scale));
            }

            DrawLabels(lines, hasBox ? new Vector2(box.center.x, box.yMin) : anchor, colour, scale);
        }

        private static void DrawEdges(Rect box, Color colour, float thickness)
        {
            var inner = Mathf.Max(0f, box.height - thickness * 2f);

            Painter.Fill(new Rect(box.xMin, box.yMin, box.width, thickness), colour);
            Painter.Fill(new Rect(box.xMin, box.yMax - thickness, box.width, thickness), colour);
            Painter.Fill(new Rect(box.xMin, box.yMin + thickness, thickness, inner), colour);
            Painter.Fill(new Rect(box.xMax - thickness, box.yMin + thickness, thickness, inner), colour);
        }

        private static void DrawCorners(Rect box, Color colour, float thickness)
        {
            var length = Mathf.Max(thickness * 2f, Mathf.Min(box.width, box.height) * CornerFraction);

            Painter.Fill(new Rect(box.xMin, box.yMin, length, thickness), colour);
            Painter.Fill(new Rect(box.xMin, box.yMin, thickness, length), colour);

            Painter.Fill(new Rect(box.xMax - length, box.yMin, length, thickness), colour);
            Painter.Fill(new Rect(box.xMax - thickness, box.yMin, thickness, length), colour);

            Painter.Fill(new Rect(box.xMin, box.yMax - thickness, length, thickness), colour);
            Painter.Fill(new Rect(box.xMin, box.yMax - length, thickness, length), colour);

            Painter.Fill(new Rect(box.xMax - length, box.yMax - thickness, length, thickness), colour);
            Painter.Fill(new Rect(box.xMax - thickness, box.yMax - length, thickness, length), colour);
        }

        private static void DrawLabels(List<string> lines, Vector2 above, Color colour, float scale)
        {
            if (lines.Count == 0)
            {
                return;
            }

            var lineHeight = LineHeight * scale;
            var width = LabelWidth * scale;
            var cursor = above.y - LabelGap * scale - lineHeight * lines.Count;
            var shadow = new Color(0f, 0f, 0f, colour.a * ShadowAlpha);
            var offset = Mathf.Max(1f, scale);

            for (var index = 0; index < lines.Count; index++)
            {
                var rect = new Rect(above.x - width * 0.5f, cursor, width, lineHeight);
                var tint = index == 0 ? colour : Palette.Fade(colour, SecondaryFade);

                Painter.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), lines[index], Skin.Centered, shadow);
                Painter.Label(rect, lines[index], Skin.Centered, tint);

                cursor += lineHeight;
            }
        }

        private static void DrawLine(Vector2 from, Vector2 to, Color colour, float thickness)
        {
            var delta = to - from;
            var length = delta.magnitude;
            if (length < 1f)
            {
                return;
            }

            var matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, from);
            Painter.Fill(new Rect(from.x, from.y - thickness * 0.5f, length, thickness), colour);
            GUI.matrix = matrix;
        }

        private static Vector2 ResolveTracerOrigin(EspTracerMode tracerMode)
        {
            return tracerMode == EspTracerMode.Centre
                ? new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)
                : new Vector2(Screen.width * 0.5f, Screen.height);
        }

        private static bool TryProject(UnityEngine.Camera camera, Vector3 worldPosition, out Vector2 point)
        {
            var projected = camera.WorldToScreenPoint(worldPosition);
            if (projected.z <= 0f)
            {
                point = Vector2.zero;
                return false;
            }

            point = new Vector2(projected.x, Screen.height - projected.y);
            return true;
        }

        private static bool TryProjectBounds(UnityEngine.Camera camera, Bounds bounds, out Rect box)
        {
            var centre = bounds.center;
            var extents = bounds.extents;
            var minX = float.MaxValue;
            var minY = float.MaxValue;
            var maxX = float.MinValue;
            var maxY = float.MinValue;

            for (var index = 0; index < 8; index++)
            {
                var corner = new Vector3(
                    centre.x + ((index & 1) == 0 ? -extents.x : extents.x),
                    centre.y + ((index & 2) == 0 ? -extents.y : extents.y),
                    centre.z + ((index & 4) == 0 ? -extents.z : extents.z));

                if (!TryProject(camera, corner, out var point))
                {
                    box = new Rect();
                    return false;
                }

                minX = Mathf.Min(minX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxX = Mathf.Max(maxX, point.x);
                maxY = Mathf.Max(maxY, point.y);
            }

            box = Rect.MinMaxRect(minX, minY, maxX, maxY);
            return box.width >= 1f && box.height >= 1f;
        }
    }
}
