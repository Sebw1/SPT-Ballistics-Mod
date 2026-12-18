using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace BallisticsImprovements
{
    [BepInPlugin("com.spt.ballisticsimprovements", "Ballistics Improvements", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource LogSource = null!;

        private void Awake()
        {
            LogSource = Logger;
            try
            {
                ModConfig.Initialize(Config);
                new Harmony("com.spt.ballisticsimprovements").PatchAll();
                Logger.LogInfo("Ballistics Improvements loaded successfully.");
            }
            catch (System.Exception ex)
            {
                Logger.LogError($"Ballistics Improvements initialization failed: {ex}");
            }
        }
    }
}
