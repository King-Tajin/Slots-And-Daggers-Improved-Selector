using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;

namespace ImprovedSelector
{
    internal static class FrameScanner
    {
        private const string FrameName = "Selection Frame";
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly Dictionary<string, FieldInfo> FieldCache = new Dictionary<string, FieldInfo>();
        private static readonly HashSet<string> LoggedErrors = new HashSet<string>();

        private static ManualLogSource log;

        internal static void Initialize(ManualLogSource logger)
        {
            log = logger;
        }

        internal static void Report(Exception e)
        {
            if (LoggedErrors.Add(e.ToString()))
            {
                log.LogError(e);
            }
        }

        internal static void AttachField<T>(T owner, string fieldName, bool inwardOnly) where T : Component
        {
            FieldInfo field = GetField(typeof(T), fieldName);
            if (field == null)
            {
                return;
            }

            GameObject frame = field.GetValue(owner) as GameObject;
            if (frame == null)
            {
                return;
            }

            foreach (SpriteRenderer renderer in frame.GetComponentsInChildren<SpriteRenderer>(true))
            {
                GlowFrame.Attach(renderer, inwardOnly);
            }
        }

        internal static void AttachNamed(Component owner, string frameName = FrameName)
        {
            AttachNamedRenderers(owner.gameObject, frameName);
        }

        internal static void AttachNamedInField<T>(T owner, string fieldName, string frameName = FrameName) where T : Component
        {
            FieldInfo field = GetField(typeof(T), fieldName);
            if (field == null)
            {
                return;
            }

            object value = field.GetValue(owner);
            Component component = value as Component;
            GameObject root = component != null ? component.gameObject : value as GameObject;
            if (root == null)
            {
                return;
            }

            AttachNamedRenderers(root, frameName);
        }

        private static void AttachNamedRenderers(GameObject root, string frameName)
        {
            foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (renderer.name == frameName)
                {
                    GlowFrame.Attach(renderer, false);
                }
            }
        }

        private static FieldInfo GetField(Type owner, string fieldName)
        {
            string key = owner.FullName + "." + fieldName;
            if (FieldCache.TryGetValue(key, out FieldInfo cached))
            {
                return cached;
            }

            FieldInfo field = owner.GetField(fieldName, Flags);
            if (field == null)
            {
                log.LogWarning("Could not find " + key + ", the game may have been updated");
            }

            FieldCache[key] = field;
            return field;
        }
    }
}
