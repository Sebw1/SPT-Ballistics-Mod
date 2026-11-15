using EFT.InventoryLogic;
using HarmonyLib;

namespace ZeroingAndBallisticsImprovements
{
    [HarmonyPatch(
        typeof(Weapon),
        nameof(Weapon.CreateOpticCalibrationData)
    )]
    public static class ZeroingPatch
    {
        [HarmonyPrefix]
        public static void Prefix(
            Weapon __instance,
            ref AmmoTemplate ammoTemplate,
            out AmmoTemplate __state
        )
        {
            // Choose the ammo template to use for zeroing calibration
            AmmoTemplate? selectedAmmo = ZeroingManager.GetLastCalibrationAmmo(__instance);

            if(selectedAmmo != null)
                ammoTemplate = selectedAmmo;

            // Pass the actual selected template to the postfix
            __state = ammoTemplate;
        }

        [HarmonyPostfix]
        public static void Postfix(
            Weapon __instance,
            AmmoTemplate __state
        )
        {
            ZeroingManager.RecordCalibration(__instance, __state);
        }
    }
}