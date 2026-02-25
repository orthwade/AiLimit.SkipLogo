// using HarmonyLib;
// using Il2Cpp;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppMovieManagerPatches
// {
//     [HarmonyPatch(typeof(MovieManager), nameof(MovieManager.Init))]
//     internal static class InitPatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(MovieManager __instance)
//         {
//             if (__instance == null)
//                 return true;


//             PluginLogger.LogInfo("=== Il2Cpp.MovieManager.Init PREFIX ===");
                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(MovieManager __instance)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.MovieManager.Init POSTFIX ===");

//             CachedObjects.MovieManager = __instance;
//         }
//     }
// }
