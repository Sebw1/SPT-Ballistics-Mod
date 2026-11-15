using EFT.InventoryLogic;
using EFT;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace ZeroingAndBallisticsImprovements
{
    [HarmonyPatch(
        typeof(Player.FirearmController),
        nameof(Player.FirearmController.Shot)
    )]
    public static class ZeroingRefreshPatch
    {
        //Tracks the last ammo template used for zeroing calibration for each weapon
        private static readonly Dictionary<Weapon, AmmoTemplate>
            LastCalibratedAmmo = new Dictionary<Weapon, AmmoTemplate>();

        //Access the player feild Inherited from ItemHandsController
        private static readonly FieldInfo PlayerField = 
            AccessTools.Field(
                typeof(Player.ItemHandsController),
                "_player"
            );

        [HarmonyPostfix]
        public static void Postfix(
            Weapon weapon,
            Ammo ammo,
            Player.FirearmController __instance
        )
        {
            if(!ModConfig.EnableDynamicZeroing.Value)
                return;

            if(weapon == null || ammo == null)
                return;

            if(PlayerField == null)
                return;

            Player? player = PlayerField.GetValue(__instance) as Player;

            if(player == null || player.IsAI)
                return;

            // Does not recalibrate if the weapon has no ammo in the chamber or magazine
            bool hasChamberedAmmo = false;

            if (weapon.HasChambers)
            {
                foreach (Slot chamber in weapon.Chambers)
                {
                    if (chamber.ContainedItem is Ammo)
                    {
                        hasChamberedAmmo = true;
                        break;
                    }
                }
            }

            bool hasMagazineAmmo = weapon.GetCurrentMagazineCount() > 0;

            if (!hasChamberedAmmo && !hasMagazineAmmo)
                return;

            // Identify the next ammo template to be used for zeroing calibration
            AmmoTemplate nextAmmo = weapon.CurrentAmmoTemplate;

            if (nextAmmo == null)
                return;
            
            // Checks whether the ammunition changed since the last shot, and only recalibrates if it has changed
            if (LastCalibratedAmmo.TryGetValue(weapon, out AmmoTemplate previousAmmo))
            {
                if (previousAmmo == nextAmmo)
                    return;
            }

            // Recalculates the trajectory points
            weapon.RecalculateOpticCalibrationPoints();

            // Request an update to the applied optic alignment
            player.ProceduralWeaponAnimation.method_2();

            // Store the ammunition used for calibration
            LastCalibratedAmmo[weapon] = nextAmmo;

            //Diagnostic Logging
            Plugin.LogSource.LogInfo(
                $"[DynamicZeroing] Recalibrated | " +
                $"Ammo velocity: {nextAmmo.InitialSpeed:F1} m/s | "
            );
        }
    }
}