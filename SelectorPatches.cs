using System;
using HarmonyLib;

namespace ImprovedSelector
{
    [HarmonyPatch(typeof(SpinnerWheel), "OnEnable")]
    internal static class SpinnerWheelFramePatch
    {
        private static void Postfix(SpinnerWheel __instance)
        {
            try
            {
                FrameScanner.AttachField(__instance, "selectionFrame", true);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(PowerUpButton), nameof(PowerUpButton.Initialize))]
    internal static class PowerUpButtonFramePatch
    {
        private static void Postfix(PowerUpButton __instance)
        {
            try
            {
                FrameScanner.AttachField(__instance, "selectionFrameActive", false);
                FrameScanner.AttachField(__instance, "selectionFramePassive", false);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(EquipmentSelectionButton), "OnEnable")]
    internal static class EquipmentButtonFramePatch
    {
        private static void Postfix(EquipmentSelectionButton __instance)
        {
            try
            {
                FrameScanner.AttachField(__instance, "lockedInFrame", false);
                FrameScanner.AttachNamed(__instance, "Frame B");
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(ModDongle), nameof(ModDongle.Setup))]
    internal static class ModDongleFramePatch
    {
        private static void Postfix(ModDongle __instance)
        {
            try
            {
                FrameScanner.AttachNamed(__instance);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(ProgressIcon), "Start")]
    internal static class ProgressIconFramePatch
    {
        private static void Postfix(ProgressIcon __instance)
        {
            try
            {
                FrameScanner.AttachNamed(__instance);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(UpgradeShopOption), "Initialize")]
    internal static class UpgradeShopOptionFramePatch
    {
        private static void Postfix(UpgradeShopOption __instance)
        {
            try
            {
                FrameScanner.AttachNamed(__instance);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(SlotSymbolInventoryIcon), nameof(SlotSymbolInventoryIcon.Inintialize))]
    internal static class SlotSymbolInventoryIconFramePatch
    {
        private static void Postfix(SlotSymbolInventoryIcon __instance)
        {
            try
            {
                FrameScanner.AttachNamed(__instance);
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(ContinueButtonManager), "Start")]
    internal static class ContinueButtonFramePatch
    {
        private static void Postfix(ContinueButtonManager __instance)
        {
            try
            {
                FrameScanner.AttachNamed(__instance);
                FrameScanner.AttachNamedInField(__instance, "animationParent");
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }

    [HarmonyPatch(typeof(LevelSelectionManager), "Start")]
    internal static class LevelSelectScreenFramePatch
    {
        private static void Postfix(LevelSelectionManager __instance)
        {
            try
            {
                FrameScanner.AttachNamedInField(__instance, "levelSelectionScreenParent", "Frame B");
            }
            catch (Exception e)
            {
                FrameScanner.Report(e);
            }
        }
    }
}
