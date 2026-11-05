using EFT.Ballistics;
using EFT.InventoryLogic;
using HarmonyLib;

namespace ZeroingAndBallisticsImprovements
{
    [HarmonyPatch(typeof(BallisticsCalculator), nameof(BallisticsCalculator.CreateShot))]
    public static class BallisticsPatch
    {
        
        [HarmonyPostfix]
        public static void Postfix(Ammo ammo, Shot __result)
        {
            if (ammo == null || __result == null)
                return;

            // Read the ammunition's reference velocity
            float referenceVelocity = ammo.InitialSpeed;

            if (referenceVelocity <= 0f)
                return;

            // Read the actual muzzle velocity
            float muzzleVelocity = __result.Speed;
            // Calculate the velocity ratio between the muzzle and reference velocity
            float velocityRatio = muzzleVelocity / referenceVelocity;

            // Save the original projectile statistics
            float originalDamage = __result.Damage;
            float originalPenetration = __result.PenetrationPower;

            if (ModConfig.EnableVelocityScaling.Value)
            {
                // Step 5: Apply our velocity-based modifiers
                __result.Damage = originalDamage * velocityRatio;
                __result.PenetrationPower = originalPenetration * velocityRatio;
            }

            // Optional Diagnostics logging, helps visualize the numerical changes
            if (ModConfig.EnableProjectileLogging.Value)
            {
                // Step 6: Log the results
                Plugin.LogSource.LogInfo(
                    $"[BallisticsPatch] Ammo: {ammo.TemplateId} | " +
                    $"Reference: {referenceVelocity:F1} m/s | " +
                    $"Muzzle: {muzzleVelocity:F1} m/s | " +
                    $"Ratio: {velocityRatio:F3} | " +
                    $"Damage: {originalDamage:F2} -> {__result.Damage:F2} | " +
                    $"Penetration: {originalPenetration:F2} -> {__result.PenetrationPower:F2}"
                );
            }
        }
    }
}