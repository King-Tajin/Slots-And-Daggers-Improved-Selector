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
        private const float InwardSigmaRatio = 0.3f;
        private const float SigmaRatio = 0.38f;
        private const float Peak = 0.95f;
        private const float Steepness = 2f;
        private const float Floor = 0.03f;
        private const float OpaqueThreshold = 0.05f;
        private const int MinimumRadius = 2;

        private static readonly Dictionary<(Sprite, GlowMode, bool), Sprite> Cache = new Dictionary<(Sprite, GlowMode, bool), Sprite>();

        internal static float PadFor(float pixelsPerUnit)
        {
            return RadiusFor(pixelsPerUnit) * 2f / pixelsPerUnit;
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

            float pixelsPerUnit = shape.pixelsPerUnit;
            int radius = RadiusFor(pixelsPerUnit);
            int inwardReach = InwardReachFor(pixelsPerUnit);
            float sigma = radius * SigmaRatio;

            int width = map.Width + radius * 2;
            int height = map.Height + radius * 2;

            float[] padded = new float[width * height];
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    padded[(y + radius) * width + x + radius] = map.Alpha[y * map.Width + x];
                }
            }

            float[] glow;
            if (mode == GlowMode.InwardSolid)
            {
                glow = InwardGradient(FindExterior(padded, width, height), width, height, inwardReach * InwardSigmaRatio);
            }
            else
            {
                glow = Blur(padded, width, height, sigma);

                if (mode == GlowMode.Inward)
                {
                    bool[] exterior = FindExterior(padded, width, height);
                    float[] mask = new float[padded.Length];
                    for (int i = 0; i < mask.Length; i++)
                    {
                        mask[i] = exterior[i] ? 0f : 1f;
                    }

                    float[] softMask = Blur(mask, width, height, Mathf.Max(0.8f, sigma * 0.5f));
                    for (int i = 0; i < glow.Length; i++)
                    {
                        glow[i] *= softMask[i];
                    }
                }
            }

            float max = 0f;
            for (int i = 0; i < glow.Length; i++)
            {
                if (glow[i] > max)
                {
                    max = glow[i];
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
                pixels[i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(value * 255f));
            }

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Improved Selector Glow",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            Vector4 border = shape.border + new Vector4(radius, radius, radius, radius);
            if (mode == GlowMode.InwardSolid)
            {
                int reach = radius + inwardReach;
                int limit = (Mathf.Min(width, height) - 2) / 2;
                border = new Vector4(
                    Mathf.Min(Mathf.Max(border.x, reach), limit),
                    Mathf.Min(Mathf.Max(border.y, reach), limit),
                    Mathf.Min(Mathf.Max(border.z, reach), limit),
                    Mathf.Min(Mathf.Max(border.w, reach), limit));
            }

            Vector2 pivot = centered ? new Vector2(0.5f, 0.5f) : new Vector2((shape.pivot.x + radius) / width, (shape.pivot.y + radius) / height);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), pivot, shape.pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
            sprite.name = "Improved Selector Glow";
            return sprite;
        }

        private static float[] Blur(float[] source, int width, int height, float sigma)
        {
            int radius = Mathf.CeilToInt(sigma * 2.5f);
            float[] kernel = new float[radius * 2 + 1];
            float total = 0f;
            for (int i = -radius; i <= radius; i++)
            {
                float weight = Mathf.Exp(-(i * i) / (2f * sigma * sigma));
                kernel[i + radius] = weight;
                total += weight;
            }

            for (int i = 0; i < kernel.Length; i++)
            {
                kernel[i] /= total;
            }

            float[] horizontal = new float[source.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float sum = 0f;
                    for (int k = -radius; k <= radius; k++)
                    {
                        int sx = x + k;
                        if (sx >= 0 && sx < width)
                        {
                            sum += source[y * width + sx] * kernel[k + radius];
                        }
                    }

                    horizontal[y * width + x] = sum;
                }
            }

            float[] result = new float[source.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float sum = 0f;
                    for (int k = -radius; k <= radius; k++)
                    {
                        int sy = y + k;
                        if (sy >= 0 && sy < height)
                        {
                            sum += horizontal[sy * width + x] * kernel[k + radius];
                        }
                    }

                    result[y * width + x] = sum;
                }
            }

            return result;
        }

        private static float[] InwardGradient(bool[] exterior, int width, int height, float sigma)
        {
            float[] distance = new float[exterior.Length];
            for (int i = 0; i < distance.Length; i++)
            {
                distance[i] = exterior[i] ? 0f : 1000000f;
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    float value = distance[index];

                    if (x > 0)
                    {
                        value = Mathf.Min(value, distance[index - 1] + 1f);
                    }

                    if (y > 0)
                    {
                        value = Mathf.Min(value, distance[index - width] + 1f);

                        if (x > 0)
                        {
                            value = Mathf.Min(value, distance[index - width - 1] + 1.4142f);
                        }

                        if (x < width - 1)
                        {
                            value = Mathf.Min(value, distance[index - width + 1] + 1.4142f);
                        }
                    }

                    distance[index] = value;
                }
            }

            for (int y = height - 1; y >= 0; y--)
            {
                for (int x = width - 1; x >= 0; x--)
                {
                    int index = y * width + x;
                    float value = distance[index];

                    if (x < width - 1)
                    {
                        value = Mathf.Min(value, distance[index + 1] + 1f);
                    }

                    if (y < height - 1)
                    {
                        value = Mathf.Min(value, distance[index + width] + 1f);

                        if (x < width - 1)
                        {
                            value = Mathf.Min(value, distance[index + width + 1] + 1.4142f);
                        }

                        if (x > 0)
                        {
                            value = Mathf.Min(value, distance[index + width - 1] + 1.4142f);
                        }
                    }

                    distance[index] = value;
                }
            }

            float[] gradient = new float[distance.Length];
            for (int i = 0; i < gradient.Length; i++)
            {
                if (exterior[i])
                {
                    continue;
                }

                float depth = Mathf.Max(distance[i] - 1f, 0f);
                gradient[i] = Mathf.Exp(-(depth * depth) / (2f * sigma * sigma));
            }

            return gradient;
        }

        private static bool[] FindExterior(float[] alpha, int width, int height)
        {
            bool[] exterior = new bool[alpha.Length];
            Stack<int> pending = new Stack<int>();

            for (int x = 0; x < width; x++)
            {
                Seed(alpha, exterior, pending, x);
                Seed(alpha, exterior, pending, (height - 1) * width + x);
            }

            for (int y = 0; y < height; y++)
            {
                Seed(alpha, exterior, pending, y * width);
                Seed(alpha, exterior, pending, y * width + width - 1);
            }

            while (pending.Count > 0)
            {
                int index = pending.Pop();
                int x = index % width;
                int y = index / width;

                if (x > 0)
                {
                    Seed(alpha, exterior, pending, index - 1);
                }

                if (x < width - 1)
                {
                    Seed(alpha, exterior, pending, index + 1);
                }

                if (y > 0)
                {
                    Seed(alpha, exterior, pending, index - width);
                }

                if (y < height - 1)
                {
                    Seed(alpha, exterior, pending, index + width);
                }
            }

            return exterior;
        }

        private static void Seed(float[] alpha, bool[] exterior, Stack<int> pending, int index)
        {
            if (exterior[index] || alpha[index] >= OpaqueThreshold)
            {
                return;
            }

            exterior[index] = true;
            pending.Push(index);
        }
    }
}
