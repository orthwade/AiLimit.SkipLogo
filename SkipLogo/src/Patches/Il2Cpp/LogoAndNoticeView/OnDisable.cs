// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppLogoAndNoticeViewPatches
// {
//     [HarmonyPatch(typeof(LogoAndNoticeView), nameof(LogoAndNoticeView.OnDisable))]
//     internal static class OnDisablePatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(LogoAndNoticeView __instance)
//         {
//             if (__instance == null)
//                 return true;
                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(LogoAndNoticeView __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.LogoAndNoticeView.OnDisable POSTFIX ===");
//         }
//     }
// }
