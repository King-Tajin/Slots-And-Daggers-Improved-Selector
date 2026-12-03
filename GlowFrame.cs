using System.Collections.Generic;
using UnityEngine;

namespace ImprovedSelector
{
    internal sealed class GlowFrame : MonoBehaviour
    {
        internal const string GlowName = "Improved Selector Glow";

        private const string ReferenceName = "Background";
        private const float SolidThreshold = 0.8f;
        private const float BloomLevel = 1f;

        private static readonly Dictionary<Sprite, bool> SolidCache = new Dictionary<Sprite, bool>();

        private SpriteRenderer source;
        private SpriteRenderer glow;
        private bool solid;
        private bool centered;

        internal static void Attach(SpriteRenderer renderer, bool inwardOnly)
        {
            if (renderer == null || renderer.sprite == null || renderer.name == GlowName || renderer.GetComponent<GlowFrame>() != null)
            {
                return;
            }

            if (!SolidCache.TryGetValue(renderer.sprite, out bool isSolid))
            {
                AlphaMap map = AlphaMap.Read(renderer.sprite);
                if (map == null)
                {
                    return;
                }

                isSolid = map.CenterCoverage > SolidThreshold;
                SolidCache[renderer.sprite] = isSolid;
            }

            SpriteRenderer shapeReference = isSolid ? FindReference(renderer) : null;
            Sprite shape = shapeReference != null ? shapeReference.sprite : renderer.sprite;

            GlowMode mode = GlowMode.Both;
            if (shapeReference == null && inwardOnly)
            {
                mode = isSolid ? GlowMode.InwardSolid : GlowMode.Inward;
            }

            bool isCentered = shapeReference != null;
            Sprite glowSprite = GlowSprite.Get(shape, mode, isCentered);
            if (glowSprite == null)
            {
                return;
            }

            GlowFrame frame = renderer.gameObject.AddComponent<GlowFrame>();
            frame.Build(renderer, glowSprite, isSolid, isCentered);
        }

        private static SpriteRenderer FindReference(SpriteRenderer renderer)
        {
            Transform root = renderer.transform.parent;
            if (root == null)
            {
                return null;
            }

            foreach (SpriteRenderer candidate in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (candidate != renderer && candidate.name == ReferenceName && candidate.sprite != null)
                {
                    return candidate;
                }
            }

            return null;
        }

        private void Build(SpriteRenderer sourceRenderer, Sprite glowSprite, bool isSolid, bool isCentered)
        {
            source = sourceRenderer;
            solid = isSolid;
            centered = isCentered;

            GameObject glowObject = new GameObject(GlowName);
            glowObject.layer = source.gameObject.layer;
            glowObject.transform.SetParent(transform, false);

            glow = glowObject.AddComponent<SpriteRenderer>();
            glow.sprite = glowSprite;
            glow.sharedMaterial = GlowMaterial.Get() ?? source.sharedMaterial;
            glow.sortingLayerID = source.sortingLayerID;
            glow.sortingOrder = source.sortingOrder;
            glow.flipX = source.flipX;
            glow.flipY = source.flipY;

            Sync();
        }

        private void LateUpdate()
        {
            if (source == null || glow == null)
            {
                return;
            }

            Sync();
        }

        private void OnDestroy()
        {
            if (glow != null)
            {
                Destroy(glow.gameObject);
            }

            if (source != null)
            {
                source.enabled = true;
            }
        }

        private void Sync()
        {
            source.enabled = false;
            glow.color = Brighten(source.color);

            glow.transform.localPosition = Vector3.zero;
            glow.transform.localRotation = Quaternion.identity;

            float pad = GlowSprite.PadFor(glow.sprite.pixelsPerUnit);

            if (source.drawMode != SpriteDrawMode.Simple)
            {
                glow.drawMode = SpriteDrawMode.Sliced;
                glow.transform.localScale = Vector3.one;
                glow.transform.localPosition = PivotOffset(source.size);
                glow.size = source.size + new Vector2(pad, pad);
                return;
            }

            if (!solid)
            {
                glow.drawMode = SpriteDrawMode.Simple;
                glow.transform.localScale = Vector3.one;
                return;
            }

            Vector3 lossy = transform.lossyScale;
            float scaleX = Mathf.Abs(lossy.x);
            float scaleY = Mathf.Abs(lossy.y);
            if (scaleX < 0.0001f || scaleY < 0.0001f)
            {
                return;
            }

            Vector2 bounds = source.sprite.bounds.size;
            glow.drawMode = SpriteDrawMode.Sliced;
            glow.transform.localScale = new Vector3(1f / scaleX, 1f / scaleY, 1f);
            glow.transform.localPosition = PivotOffset(bounds);
            glow.size = new Vector2(bounds.x * scaleX + pad, bounds.y * scaleY + pad);
        }

        private Vector3 PivotOffset(Vector2 extent)
        {
            if (!centered)
            {
                return Vector3.zero;
            }

            Vector2 pivot = source.sprite.pivot / source.sprite.rect.size;
            return new Vector3((0.5f - pivot.x) * extent.x, (0.5f - pivot.y) * extent.y, 0f);
        }

        private static Color Brighten(Color color)
        {
            float peak = Mathf.Max(color.r, color.g, color.b);
            if (peak < 0.001f)
            {
                return color;
            }

            float scale = BloomLevel / peak;
            return new Color(color.r * scale, color.g * scale, color.b * scale, color.a);
        }
    }
}
