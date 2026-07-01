using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("com.y17r.aoq.noflarecooldown", "No Flare Cooldown", "1.0.0")]
public class NoFlareCooldownMod : BaseUnityPlugin
{
    private void Awake()
    {
        Harmony harmony = new Harmony("com.y17r.aoq.noflarecooldown");
        harmony.PatchAll();
    }

    [HarmonyPatch(typeof(NetworkFlareGun), "Update")]
    class Patch_NetworkFlareGun_Update
    {
        static void Prefix(NetworkFlareGun __instance)
        {
            // Force allow firing
            __instance.GetType().GetField("canFire", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(__instance, true);
        }

        static void Postfix(NetworkFlareGun __instance)
        {
            // Cancel any Invoke for ReloadFlare
            __instance.CancelInvoke("ReloadFlare");
        }
    }
}
