using System;
using BepInEx;
using HarmonyLib;
using BepInEx.Logging;

namespace ZeroingAndBallisticsImprovements
{
    [BepInPlugin(
        "com.ZeroingAndBallisticsImprovements",
        "Zeroing and Ballistics Improvements",
        "0.1.0"
    )]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource LogSource = null!;
        private void Awake()
        {
            LogSource = Logger;
            try
            {
                // Register the user-configured settings
                ModConfig.Initialize(Config);
                // Install Harmony patches
                var harmony = new Harmony(
                    "com.ZeroingAndBallisticsImprovements.ballistics"
                );

                harmony.PatchAll();

                Logger.LogInfo("Zeroing and Ballistics Improvements loaded successfully.");
            }      
            catch (System.Exception ex)
            {
                Logger.LogError(
                    $"Mod initialization failed: {ex}"
                );
            }
        }
    }
}


