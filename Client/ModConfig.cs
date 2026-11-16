using BepInEx.Configuration;
using UnityEngine;

namespace ZeroingAndBallisticsImprovements
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> EnableVelocityScaling = null!;
        public static ConfigEntry<bool> EnableProjectileLogging = null!;
        public static ConfigEntry<bool> EnableDynamicZeroing = null!;
        public static ConfigEntry<ZeroingMode> ZeroingModeSetting = null!;
        public static ConfigEntry<KeyboardShortcut> ManualZeroingKey = null!;
        public static void Initialize(ConfigFile config)
        {
            EnableVelocityScaling = config.Bind(
                "Ballistics",
                "Enable Velocity Scaling",
                true,
                "Scale projectile damage and penetration based on muzzle velocity"
            );

            EnableProjectileLogging = config.Bind(
                "Debugging",
                "Enable Projectile Logging",
                false,
                "Log ammunition velocity, damage, and penetration for each shot"
            );

            EnableDynamicZeroing = config.Bind(
                "Zeroing",
                "Enable Dynamic Zeroing",
                true,
                "Automatically Calibrate the weapon's zeroing based on the currently loaded ammunition"
            );

            ZeroingModeSetting = config.Bind(
                "Zeroing",
                "Zeroing Mode",
                ZeroingMode.Automatic,
                "Automatic: recalibrate after ammunition change. " +
                "Manual: recalibrate only when the manual zeroing key is pressed"
            );

            ManualZeroingKey = config.Bind(
                "Zeroing",
                "Manual Zeroing Key",
                new KeyboardShortcut(KeyCode.Home),
                "Key to manually adjust the weapon's zeroing for the currently loaded ammo"
            );
        }
    }
}