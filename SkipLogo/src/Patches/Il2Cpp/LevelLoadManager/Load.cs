// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppLevelLoadManagerPatches
// {
//     [HarmonyPatch(typeof(LevelLoadManager), nameof(LevelLoadManager.Load),
//     new[] { typeof(int), typeof(Il2CppSystem.Action) })]
//     internal static class LoadPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(LevelLoadManager __instance, ref int levelID, ref Il2CppSystem.Action onLoadComplete)
//         {
//             if (__instance == null)
//                 return true;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.Load PREFIX ===");
//             PluginLogger.LogInfo($"Level ID: {levelID}");

                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(LevelLoadManager __instance, ref int levelID, ref Il2CppSystem.Action onLoadComplete)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.Load POSTFIX ===");
//             PluginLogger.LogInfo($"Level ID: {levelID}");
//         }
//     }
// }
