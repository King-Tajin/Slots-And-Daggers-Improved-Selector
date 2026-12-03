using UnityEngine;

namespace ImprovedSelector
{
    internal sealed class AlphaMap
    {
        internal readonly int Width;
        internal readonly int Height;
        internal readonly float[] Alpha;
        internal readonly float CenterCoverage;

        private AlphaMap(int width, int height, float[] alpha)
        {
            Width = width;
            Height = height;
            Alpha = alpha;

            float sum = 0f;
            int count = 0;
            for (int y = height / 4; y < height * 3 / 4; y++)
            {
                for (int x = width / 4; x < width * 3 / 4; x++)
                {
                    sum += alpha[y * width + x];
                    count++;
                }
            }

            CenterCoverage = count > 0 ? sum / count : 1f;
        }

        internal static AlphaMap Read(Sprite sprite)
        {
            if (sprite == null || sprite.texture == null)
            {
                return null;
            }

            Rect rect = sprite.rect;
            Rect textureRect = sprite.textureRect;
            int width = Mathf.RoundToInt(rect.width);
            int height = Mathf.RoundToInt(rect.height);
            if (width <= 0 || height <= 0 || Mathf.RoundToInt(textureRect.width) != width || Mathf.RoundToInt(textureRect.height) != height)
            {
                return null;
            }

            Texture texture = sprite.texture;
            Vector2 scale = new Vector2(textureRect.width / texture.width, textureRect.height / texture.height);
            Vector2 offset = new Vector2(textureRect.x / texture.width, textureRect.y / texture.height);

            RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            Texture2D readback = new Texture2D(width, height, TextureFormat.RGBA32, false);

            try
            {
                Graphics.Blit(texture, target, scale, offset);
                RenderTexture.active = target;
                readback.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);

                Color32[] pixels = readback.GetPixels32();
                float[] alpha = new float[pixels.Length];
                for (int i = 0; i < pixels.Length; i++)
                {
                    alpha[i] = pixels[i].a / 255f;
                }

                return new AlphaMap(width, height, alpha);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(readback);
            }
        }
    }
}
