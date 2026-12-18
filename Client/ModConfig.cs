using BepInEx.Configuration;
using UnityEngine;

namespace BallisticsImprovements
{
    public static class ModConfig
    {
        public static ConfigEntry<bool> EnableVelocityScaling = null!;
        public static ConfigEntry<bool> EnableProjectileLogging = null!;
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
        }
    }
}