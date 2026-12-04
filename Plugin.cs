using System;
using BepInEx;
using HarmonyLib;

namespace ImprovedSelector
{
    [BepInPlugin("com.king_tajin.improvedselector", "Improved Selector", "0.3.3")]
    [BepInProcess("Slots and Daggers.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            FrameScanner.Initialize(Logger);

            Harmony harmony = new Harmony("com.king_tajin.improvedselector");
            foreach (Type patch in new[]
            {
                typeof(SpinnerWheelFramePatch),
                typeof(PowerUpButtonFramePatch),
                typeof(EquipmentButtonFramePatch),
                typeof(ModDongleFramePatch),
                typeof(ProgressIconFramePatch),
                typeof(UpgradeShopOptionFramePatch),
                typeof(SlotSymbolInventoryIconFramePatch),
                typeof(ContinueButtonFramePatch),
                typeof(LevelSelectScreenFramePatch)
            })
            {
                try
                {
                    harmony.PatchAll(patch);
                }
                catch (Exception e)
                {
                    Logger.LogError(e);
                }
            }

            Logger.LogInfo("Improved Selector loaded");
        }
    }
}
