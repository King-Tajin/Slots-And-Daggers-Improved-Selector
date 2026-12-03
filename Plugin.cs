using System;
using System.Collections.Generic;
using BepInEx;
using UnityEngine;

namespace ImprovedSelector
{
    [BepInPlugin("com.king_tajin.improvedselector", "Improved Selector", "0.3.1")]
    [BepInProcess("Slots and Daggers.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private const float FullScanInterval = 1f;

        private readonly HashSet<string> loggedErrors = new HashSet<string>();
        private float nextFullScan;

        private void Awake()
        {
            Logger.LogInfo("Improved Selector loaded");
        }

        private void LateUpdate()
        {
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
                if (loggedErrors.Add(e.ToString()))
                {
                    Logger.LogError(e);
                }
            }
        }
    }
}
