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
            ref AmmoTemplate ammoTemplate
        )
        {
            if(!ModConfig.EnableDynamicZeroing.Value)
                return;

            // Ammunition originally selected by the weapon
            AmmoTemplate originalAmmo = ammoTemplate;

            // Retrieve the ammunition selected by the weapon
            AmmoTemplate currentAmmo = __instance.CurrentAmmoTemplate;

            if(currentAmmo == null)
                return;

            //Diagnostic Logging
            Plugin.LogSource.LogInfo(
                $"[ZeroingPatch] Calibration Calculated | " +
                $"DefaultAmmo: {originalAmmo._id} | " +
                $"CurrentAmmo: {currentAmmo._id} | "
            );

            // Replace the default ammo template with the current ammo template
            ammoTemplate = currentAmmo;
        }
    }
}