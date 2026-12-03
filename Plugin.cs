using System;
using BepInEx;
using UnityEngine;

namespace ImprovedSelector
{
    [BepInPlugin("com.king_tajin.improvedselector", "Improved Selector", "0.3.1")]
    [BepInProcess("Slots and Daggers.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private const float FullScanInterval = 1f;

        private float nextFullScan;
        private bool scanFailed;

        private void Awake()
        {
            Logger.LogInfo("Improved Selector loaded");
        }

        private void LateUpdate()
        {
            if (scanFailed)
            {
                return;
            }

            try
            {
                FrameScanner.ScanOwners();

                if (Time.unscaledTime >= nextFullScan)
                {
                    nextFullScan = Time.unscaledTime + FullScanInterval;
                    FrameScanner.ScanAll();
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                scanFailed = true;
            }
        }
    }
}
