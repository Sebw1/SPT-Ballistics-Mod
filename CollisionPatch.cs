using EFT.Ballistics;
using HarmonyLib;
using UnityEngine;

namespace BallisticsMod
{
    [HarmonyPatch(typeof(Shot), nameof(Shot.HandleCollision))]
    public static class CollisionPatch
    {
        public struct CollisionState
        {
            public float DamageBefore;
            public float PenetrationBefore;
        }
        [HarmonyPrefix]
        public static void Prefix(
            Shot __instance, 
            out CollisionState __state)
        {
            __state = new CollisionState
            {
                DamageBefore = __instance.Damage,
                PenetrationBefore = __instance.PenetrationPower
            };
        }

        [HarmonyPostfix]
        public static void Postfix(
            Shot __instance,
            CollisionState __state)
        {
            // read the velocity corrected to the collision point
            Vector3 velocity = AccessTools.Field(
                typeof(Shot), "_currentVelocity"
            ).GetValue(__instance) is Vector3 v
                ? v
                : Vector3.zero;

            float impactSpeed = velocity.magnitude;
            float initialSpeed = __instance.InitialSpeed;
            float ratio = initialSpeed > 0f
                ? Mathf.Clamp01(impactSpeed / initialSpeed)
                : 0f;
            float coefficient = Mathf.Clamp01(__instance.DamageDegradationCoefficient);

            float factor = coefficient + (1f - coefficient) * ratio;

            Plugin.LogSource.LogInfo(
                $"[Collision]" + 
                $"Impact speed: {impactSpeed:F1} m/s | " +
                $"Initial speed: {initialSpeed:F1} m/s | " + 
                $"Ratio: {ratio:F3} | " +
                $"Coefficient: {coefficient:F2} | " +
                $"Factor: {factor:F3} | " +
                $"Forward hit: {__instance.IsForwardHit} | " + 
                $"Damge: {__state.DamageBefore:F2} -> {__instance.Damage:F2} | " +
                $"Penetration: {__state.PenetrationBefore:F2} -> {__instance.PenetrationPower:F2}"
            );
            
        }
    
    }
}