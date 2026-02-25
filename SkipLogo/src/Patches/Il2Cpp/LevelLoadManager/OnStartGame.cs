// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppLevelLoadManagerPatches
// {
//     [HarmonyPatch(typeof(LevelLoadManager), nameof(LevelLoadManager.OnStartGame))]
//     internal static class OnStartGamePatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return true;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.OnStartGame PREFIX ===");

                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(LevelLoadManager __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.LevelLoadManager.OnStartGame POSTFIX ===");
//         }
//     }
// }
