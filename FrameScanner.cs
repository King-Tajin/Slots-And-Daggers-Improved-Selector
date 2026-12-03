using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ImprovedSelector
{
    internal static class FrameScanner
    {
        private const string FrameName = "Selection Frame";

        private static readonly Type[] NamedOwners =
        {
            typeof(ModDongle),
            typeof(ProgressIcon),
            typeof(UpgradeShopOption)
        };

        private static readonly FieldTarget[] Targets =
        {
            new FieldTarget(typeof(SpinnerWheel), "selectionFrame", true),
            new FieldTarget(typeof(PowerUpButton), "selectionFrameActive", false),
            new FieldTarget(typeof(PowerUpButton), "selectionFramePassive", false),
            new FieldTarget(typeof(EquipmentSelectionButton), "lockedInFrame", false)
        };

        private static readonly HashSet<int> HandledOwners = new HashSet<int>();

        internal static void ScanOwners()
        {
            foreach (FieldTarget target in Targets)
            {
                target.Attach();
            }

            foreach (Type owner in NamedOwners)
            {
                foreach (UnityEngine.Object instance in UnityEngine.Object.FindObjectsByType(owner, FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    Component component = instance as Component;
                    if (component == null || !HandledOwners.Add(instance.GetInstanceID()))
                    {
                        continue;
                    }

                    foreach (SpriteRenderer renderer in component.GetComponentsInChildren<SpriteRenderer>(true))
                    {
                        if (renderer.name == FrameName)
                        {
                            GlowFrame.Attach(renderer, false);
                        }
                    }
                }
            }
        }

        internal static void ScanAll()
        {
            foreach (SpriteRenderer renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (renderer.name == FrameName)
                {
                    GlowFrame.Attach(renderer, false);
                }
            }
        }

        private sealed class FieldTarget
        {
            private readonly bool inwardOnly;
            private readonly HashSet<int> handled = new HashSet<int>();

            internal FieldTarget(Type owner, string fieldName, bool inwardOnly)
            {
                Owner = owner;
                this.inwardOnly = inwardOnly;
                Field = owner.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }

            private Type Owner { get; }

            private FieldInfo Field { get; }

            internal void Attach()
            {
                if (Field == null)
                {
                    return;
                }

                foreach (UnityEngine.Object instance in UnityEngine.Object.FindObjectsByType(Owner, FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    int id = instance.GetInstanceID();
                    if (handled.Contains(id))
                    {
                        continue;
                    }

                    GameObject frame = Field.GetValue(instance) as GameObject;
                    if (frame == null)
                    {
                        continue;
                    }

                    handled.Add(id);

                    foreach (SpriteRenderer renderer in frame.GetComponentsInChildren<SpriteRenderer>(true))
                    {
                        GlowFrame.Attach(renderer, inwardOnly);
                    }
                }
            }
        }
    }
}
