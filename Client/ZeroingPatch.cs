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

            // Retrieve the ammunition selected by the weapon
            AmmoTemplate currentAmmo = __instance.CurrentAmmoTemplate;

            if(currentAmmo == null)
                return;

            // Replace the default ammo template with the current ammo template
            ammoTemplate = currentAmmo;
        }
    }
}