using BepInEx.Configuration;

namespace ZeroingAndBallisticsImprovements
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> EnableVelocityScaling = null!;
        public static ConfigEntry<bool> EnableProjectileLogging = null!;

        public static ConfigEntry<bool> EnableDynamicZeroing = null!;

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

            EnableDynamicZeroing.SettingChanged += (sender, args) =>
            {
                Plugin.LogSource.LogInfo(
                    "[DynamicZeroing] Dynamic Zeroing is now " +
                    (EnableDynamicZeroing.Value ? "Enabled" : "Disabled")
                );
            };
        }
    }
}