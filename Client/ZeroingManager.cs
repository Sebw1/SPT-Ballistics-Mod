using System.Collections.Generic;
using EFT.InventoryLogic;

namespace ZeroingAndBallisticsImprovements
{
    public static class ZeroingManager
    {
        // Tracks the last ammo template used for zeroing calibration for each weapon
        private static readonly Dictionary<Weapon, AmmoTemplate>
            LastCalibratedAmmo = new Dictionary<Weapon, AmmoTemplate>();

        public static AmmoTemplate? GetLoadedAmmo(Weapon weapon)
        {
            if (weapon == null)
                return null;

            // Check whether the actual ammo is available
            bool hasAmmo = false;

            if (weapon.HasChambers)
            {
                foreach (Slot chamber in weapon.Chambers)
                {
                    if (chamber.ContainedItem is Ammo)
                    {
                        hasAmmo = true;
                        break;
                    }
                }
            }
    
            if (!hasAmmo && weapon.GetCurrentMagazineCount() > 0)
            {
                hasAmmo = true;
            }

            if (!hasAmmo)
                return null;

            return weapon.CurrentAmmoTemplate;
        }

        public static AmmoTemplate? GetLastCalibrationAmmo(Weapon weapon)
        {
            // When dynamic zeroing is disabled, return the weapon's default ammo template
            if (!ModConfig.EnableDynamicZeroing.Value)
                return weapon.Template.DefAmmoTemplate;

            // Prefer actual loaded ammo
            AmmoTemplate? loadedAmmo = GetLoadedAmmo(weapon);

            if (loadedAmmo != null)
                return loadedAmmo;

            // Prefer the last calibrated ammo if available
            if (LastCalibratedAmmo.TryGetValue(weapon, out AmmoTemplate? previousAmmo))
                return previousAmmo;

            // No previous calibration ammo, return the weapon's default ammo template
            return weapon.Template.DefAmmoTemplate;
        }

        public static bool NeedsRecalibration(Weapon weapon, AmmoTemplate? ammo)
        {
            return !LastCalibratedAmmo.TryGetValue(weapon, out AmmoTemplate? previousAmmo) || previousAmmo != ammo;
        }

        public static void RecordCalibration(Weapon weapon, AmmoTemplate ammo)
        { 
            LastCalibratedAmmo[weapon] = ammo;
        }
    }
}