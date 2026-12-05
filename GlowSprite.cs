using System.Collections.Generic;
using UnityEngine;

namespace ImprovedSelector
{
    internal enum GlowMode
    {
        Both,
        Inward,
        InwardSolid
    }

    internal static class GlowSprite
    {
        private const float ReachWorld = 0.04f;
        private const float InwardWorld = 0.03f;
        private const float OutlineSigmaRatio = 0.4f;
        private const float InwardSigmaScale = 0.6f;
        private const float ClipWidth = 0.3f;
        private const float SolidClipStart = -0.25f;
        private const float HalfLine = 0.5f;
        private const float TaperStart = 0.5f;
        private const float Peak = 0.95f;
        private const float Steepness = 2f;
        private const float Floor = 0.03f;
        private const float OpaqueThreshold = 0.05f;
        private const float SolidCoverage = 0.8f;
        private const int MinimumRadius = 2;
        private const int Resolution = 6;
        private const int MaxPixels = 4194304;
        private const float CornerRadius = 1.25f;

        private static readonly float[] Dither = { 0f, 8f, 2f, 10f, 12f, 4f, 14f, 6f, 3f, 11f, 1f, 9f, 15f, 7f, 13f, 5f };

        private static readonly Dictionary<Sprite, float> Pads = new Dictionary<Sprite, float>();

        private static readonly Dictionary<(Sprite, GlowMode, bool), Sprite> Cache = new Dictionary<(Sprite, GlowMode, bool), Sprite>();

        internal static float PadFor(Sprite glowSprite)
        {
            return Pads.TryGetValue(glowSprite, out float pad) ? pad : 0f;
        }

        internal static Sprite Get(Sprite shape, GlowMode mode, bool centered)
        {
            if (shape == null)
            {
                return null;
            }

            (Sprite, GlowMode, bool) key = (shape, mode, centered);
            if (Cache.TryGetValue(key, out Sprite cached))
            {
                return cached;
            }

            Sprite created = Create(shape, mode, centered);
            Cache[key] = created;
            return created;
        }

        private static int RadiusFor(float pixelsPerUnit)
        {
            return Mathf.Max(MinimumRadius, Mathf.RoundToInt(ReachWorld * pixelsPerUnit));
        }

        private static int InwardReachFor(float pixelsPerUnit)
        {
            return Mathf.Max(MinimumRadius, Mathf.RoundToInt(InwardWorld * pixelsPerUnit));
        }

        private static Sprite Create(Sprite shape, GlowMode mode, bool centered)
        {
            AlphaMap map = AlphaMap.Read(shape);
            if (map == null)
            {
                return null;
            }

            bool solid = map.CenterCoverage > SolidCoverage;
            if (!Measure(map, solid, out float left, out float right, out float bottom, out float top))
            {
                return null;
            }

            float pixelsPerUnit = shape.pixelsPerUnit;
            int radius = RadiusFor(pixelsPerUnit);
            int inwardReach = InwardReachFor(pixelsPerUnit);

            int baseWidth = map.Width + radius * 2;
            int baseHeight = map.Height + radius * 2;
            int scale = Mathf.Max(1, Resolution);
            while (scale > 1 && (long)baseWidth * scale * baseHeight * scale > MaxPixels)
            {
                scale--;
            }

            int width = baseWidth * scale;
            int height = baseHeight * scale;

            float sigma = radius * OutlineSigmaRatio;
            float inwardSigma = Mathf.Max(inwardReach, 1) * InwardSigmaScale;

            float centerX = (left + right) * 0.5f;
            float centerY = (bottom + top) * 0.5f;
            float halfWidth = (right - left) * 0.5f;
            float halfHeight = (top - bottom) * 0.5f;
            float corner = Mathf.Clamp(CornerRadius, 0f, Mathf.Min(halfWidth, halfHeight));

            float[] glow = new float[width * height];
            float max = 0f;
            for (int y = 0; y < height; y++)
            {
                float py = (y + 0.5f) / scale - radius;
                for (int x = 0; x < width; x++)
                {
                    float px = (x + 0.5f) / scale - radius;
                    float distance = RoundedDistance(px - centerX, py - centerY, halfWidth, halfHeight, corner);
                    float value = Evaluate(distance, mode, solid, sigma, inwardSigma, radius);
                    glow[y * width + x] = value;
                    if (value > max)
                    {
                        max = value;
                    }
                }
            }

            if (max <= 0f)
            {
                return null;
            }

            Color32[] pixels = new Color32[glow.Length];
            for (int i = 0; i < glow.Length; i++)
            {
                float value = Mathf.Pow(Mathf.Clamp01((glow[i] / max - Floor) / (1f - Floor)), Steepness) * Peak;
                float threshold = (Dither[(i / width % 4) * 4 + i % width % 4] + 0.5f) / 16f;
                pixels[i] = new Color32(255, 255, 255, (byte)Mathf.Min(255, Mathf.FloorToInt(value * 255f + threshold)));
            }

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Improved Selector Glow",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            int limit = (Mathf.Min(baseWidth, baseHeight) - 2) / 2;
            float extent = corner + radius;
            Vector4 border = new Vector4(
                Mathf.Min(radius + left + extent, limit),
                Mathf.Min(radius + bottom + extent, limit),
                Mathf.Min(radius + (map.Width - right) + extent, limit),
                Mathf.Min(radius + (map.Height - top) + extent, limit)) * scale;

            Vector2 pivot = centered ? new Vector2(0.5f, 0.5f) : new Vector2((shape.pivot.x + radius) / baseWidth, (shape.pivot.y + radius) / baseHeight);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), pivot, pixelsPerUnit * scale, 0, SpriteMeshType.FullRect, border);
            sprite.name = "Improved Selector Glow";
            Pads[sprite] = radius * 2f / pixelsPerUnit;
            return sprite;
        }

        private static float RoundedDistance(float dx, float dy, float halfWidth, float halfHeight, float corner)
        {
            float qx = Mathf.Abs(dx) - (halfWidth - corner);
            float qy = Mathf.Abs(dy) - (halfHeight - corner);
            float ox = Mathf.Max(qx, 0f);
            float oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - corner;
        }

        private static float Falloff(float offset, float sigma, float reach)
        {
            float taper = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((offset - reach * TaperStart) / (reach * (1f - TaperStart))));
            return Mathf.Exp(-(offset * offset) / (2f * sigma * sigma)) * taper;
        }

        private static float Clip(float distance, float start)
        {
            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((distance - start) / ClipWidth));
        }

        private static float Evaluate(float distance, GlowMode mode, bool solid, float sigma, float inwardSigma, float reach)
        {
            if (mode == GlowMode.InwardSolid)
            {
                float depth = Mathf.Max(-distance, 0f);
                return Mathf.Exp(-(depth * depth) / (2f * inwardSigma * inwardSigma)) * Clip(distance, SolidClipStart);
            }

            if (solid)
            {
                return Falloff(Mathf.Max(distance, 0f), sigma, reach);
            }

            if (mode == GlowMode.Inward)
            {
                return Falloff(Mathf.Max(-distance - HalfLine, 0f), sigma, reach) * Clip(distance, 0f);
            }

            return Falloff(Mathf.Max(Mathf.Abs(distance) - HalfLine, 0f), sigma, reach);
        }

        private static bool Measure(AlphaMap map, bool solid, out float left, out float right, out float bottom, out float top)
        {
            left = 0f;
            right = 0f;
            bottom = 0f;
            top = 0f;

            if (!Side(map, true, true, out float leftEdge, out float leftThickness)
                || !Side(map, true, false, out float rightEdge, out float rightThickness)
                || !Side(map, false, true, out float bottomEdge, out float bottomThickness)
                || !Side(map, false, false, out float topEdge, out float topThickness))
            {
                return false;
            }

            float inset = solid ? 0f : 0.5f;
            left = leftEdge + leftThickness * inset;
            right = map.Width - (rightEdge + rightThickness * inset);
            bottom = bottomEdge + bottomThickness * inset;
            top = map.Height - (topEdge + topThickness * inset);

            return right - left > 1f && top - bottom > 1f;
        }

        private static bool Side(AlphaMap map, bool horizontal, bool fromStart, out float edge, out float thickness)
        {
            edge = 0f;
            thickness = 0f;

            int length = horizontal ? map.Width : map.Height;
            int lines = horizontal ? map.Height : map.Width;
            int first = lines / 3;
            int last = Mathf.Max(first + 1, lines - lines / 3);
            int limit = Mathf.Max(1, length / 2);

            List<float> edges = new List<float>();
            List<float> thicknesses = new List<float>();
            for (int line = first; line < last; line++)
            {
                int found = -1;
                for (int i = 0; i < length; i++)
                {
                    if (Sample(map, horizontal, line, fromStart ? i : length - 1 - i) > OpaqueThreshold)
                    {
                        found = i;
                        break;
                    }
                }

                if (found < 0)
                {
                    continue;
                }

                int run = 0;
                for (int i = found; i < length && run < limit; i++)
                {
                    if (Sample(map, horizontal, line, fromStart ? i : length - 1 - i) <= OpaqueThreshold)
                    {
                        break;
                    }

                    run++;
                }

                edges.Add(found);
                thicknesses.Add(run);
            }

            if (edges.Count == 0)
            {
                return false;
            }

            edge = Median(edges);
            thickness = Median(thicknesses);
            return true;
        }

        private static float Sample(AlphaMap map, bool horizontal, int line, int position)
        {
            return horizontal ? map.Alpha[line * map.Width + position] : map.Alpha[position * map.Width + line];
        }

        private static float Median(List<float> values)
        {
            values.Sort();
            return values[values.Count / 2];
        }
    }
}
