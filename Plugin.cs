using BepInEx;
using HarmonyLib;
using BepInEx.Logging;

namespace MyFirstSPTMod
{
    [BepInPlugin(
        "com.myfirstsptmod.plugin",
        "My First SPT Mod",
        "1.0.0"
    )]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource LogSource = null!;
        private void Awake()
        {
            LogSource = Logger;
            Logger.LogInfo("Ballistics Mod: Awake started");

            try
            {
                var harmony = new Harmony(
                    "com.myfirstsptmod.ballistics"
                );

                Logger.LogInfo("Ballistics Mod: Starting PatchAll");

                harmony.PatchAll();

                var targetMethod = AccessTools.Method(
                    typeof(EFT.Ballistics.BallisticsCalculator),
                    "CreateShot"
                );

                if (targetMethod == null)
                {
                    Logger.LogError("CreateShot method not found!");
                }
                else
                {
                    var patchInfo = Harmony.GetPatchInfo(targetMethod);

                    if (patchInfo == null)
                    {
                        Logger.LogWarning(
                            "CreateShot exists, but has no Harmony patches!"
                        );
                    }
                    else
                    {
                        Logger.LogInfo(
                            $"CreateShot patch info: {patchInfo.Postfixes.Count} postfix(es)"
                        );

                        foreach (var postfix in patchInfo.Postfixes)
                        {
                            Logger.LogInfo(
                                $"Postfix owner: {postfix.owner}"
                            );
                        }
                    }
                }

                Logger.LogInfo("Ballistics Mod: Patches installed successfully!");
            }
            catch (System.Exception ex)
            {
                Logger.LogError(
                    $"Ballistics Mod: Harmony patching failed!\n{ex}"
                );
            }
        }
    }
}


