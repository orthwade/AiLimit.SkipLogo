// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppLevelLoadManagerPatches
// {
//     [HarmonyPatch(typeof(LevelLoadManager), nameof(LevelLoadManager._LoadBranchWorld_b__27_0))]
//     internal static class _LoadBranchWorld_b__27_0Patch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return true;

                

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager._LoadBranchWorld_b__27_0 PREFIX ===");

//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager._LoadBranchWorld_b__27_0 POSTFIX ===");
//         }
//     }
// }
