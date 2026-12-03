using UnityEngine;

namespace ImprovedSelector
{
    internal static class GlowMaterial
    {
        private static readonly string[] ShaderNames = { "Sprites/Default", "UI/Default" };

        private static Material cached;
        private static bool searched;

        internal static Material Get()
        {
            if (cached != null || searched)
            {
                return cached;
            }

            searched = true;

            foreach (string name in ShaderNames)
            {
                Shader shader = Shader.Find(name);
                if (shader != null)
                {
                    cached = new Material(shader)
                    {
                        name = "Improved Selector Glow"
                    };
                    return cached;
                }
            }

            BepInEx.Logging.Logger.CreateLogSource("Improved Selector").LogWarning("No alpha blended shader found, the glow will use the frame material");
            return null;
        }
    }
}
