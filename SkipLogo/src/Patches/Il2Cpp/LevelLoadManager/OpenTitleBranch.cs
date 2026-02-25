// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppLevelLoadManagerPatches
// {
//     [HarmonyPatch(typeof(LevelLoadManager), nameof(LevelLoadManager.OpenTitleBranch))]
//     internal static class OpenTitleBranchPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return true;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.OpenTitleBranch PREFIX ===");

                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.OpenTitleBranch POSTFIX ===");
//         }
//     }
// }
