// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppTitleViewPatches
// {
//     [HarmonyPatch(typeof(TitleView), nameof(TitleView.Awake))]
//     internal static class AwakePatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(TitleView __instance)
//         {
//             if (__instance == null)
//                 return true;
                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(TitleView __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.TitleView.Awake POSTFIX ===");
//         }
//     }
// }
