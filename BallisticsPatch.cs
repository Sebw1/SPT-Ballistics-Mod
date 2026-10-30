using EFT.Ballistics;
using EFT.InventoryLogic;
using HarmonyLib;

namespace BallisticsMod
{
    [HarmonyPatch(typeof(BallisticsCalculator), nameof(BallisticsCalculator.CreateShot))]
    public static class BallisticsPatch
    {
        
        [HarmonyPostfix]
        public static void Postfix(Ammo ammo, Shot __result)
        {
            Plugin.LogSource.LogInfo(
                "BallisticsPatch.Postfix was called!"
            );

            if (ammo == null || __result == null)
                return;

            // Step 1: Read the ammunition's reference velocity
            float referenceVelocity = ammo.InitialSpeed;

            if (referenceVelocity <= 0f)
                return;

            // Step 2: Read the actual muzzle velocity
            float muzzleVelocity = __result.Speed;

            // Step 3: Calculate the velocity ratio
            float velocityRatio = muzzleVelocity / referenceVelocity;

            // Step 4: Save the original projectile statistics
            float originalDamage = __result.Damage;
            float originalPenetration = __result.PenetrationPower;

            // Step 5: Apply our velocity-based modifiers
            __result.Damage = originalDamage * velocityRatio;
            __result.PenetrationPower = originalPenetration * velocityRatio;

            // Step 6: Log the results
            Plugin.LogSource.LogInfo(
                $"[BallisticsMod] Ammo: {ammo.TemplateId} | " +
                $"Reference: {referenceVelocity:F1} m/s | " +
                $"Muzzle: {muzzleVelocity:F1} m/s | " +
                $"Ratio: {velocityRatio:F3} | " +
                $"Damage: {originalDamage:F2} -> {__result.Damage:F2} | " +
                $"Penetration: {originalPenetration:F2} -> {__result.PenetrationPower:F2}"
            );
        }
    }
}