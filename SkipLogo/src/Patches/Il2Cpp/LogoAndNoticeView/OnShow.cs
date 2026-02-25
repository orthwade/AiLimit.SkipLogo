using HarmonyLib;
using Il2Cpp;
using Il2CppSenseGames.ActionSequenceSystem;
using MelonLoader;
using UnityEngine;
using UnityEngine.Playables;

namespace owd.SkipLogo.Patches.Il2CppLogoAndNoticeViewPatches
{
    [HarmonyPatch(typeof(LogoAndNoticeView), nameof(LogoAndNoticeView.OnShow))]
    internal static class OnShowPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(LogoAndNoticeView __instance)
        {
            if (__instance == null)
                return true;
            return true;
        }

        [HarmonyPostfix]
        private static void Postfix(LogoAndNoticeView __instance)
        {
            if (__instance == null)
                return;

            // PluginLogger.LogInfo("=== Il2Cpp.LogoAndNoticeView.OnShow POSTFIX ===");

            __instance.OnDisable();
            __instance.Hide();
            Time.timeScale = 5.5f;
        }
    }
}
