// using HarmonyLib;
// using Il2Cpp;
// using Il2CppGameDef;
// using MelonLoader;

// namespace owd.SkipLogo.Patches.Il2CppMovieManagerPatches
// {
//     [HarmonyPatch(typeof(MovieManager), nameof(MovieManager.PlayMovie),
//     new[] { typeof(MovieType), typeof(Il2CppSystem.Action), typeof(float) })]
//     internal static class PlayMoviePatch
//     {
//         [HarmonyPrefix]
//         private static bool Prefix(MovieManager __instance)
//         {
//             if (__instance == null)
//                 return true;

                
//             return true;
//         }

//         [HarmonyPostfix]
//         private static void Postfix(MovieManager __instance, MovieType type)
//         {
//             if (__instance == null)
//                 return;

//             PluginLogger.LogInfo("=== Il2Cpp.MovieManager.PlayMovie POSTFIX ===");

//             PluginLogger.LogInfo($"MovieType: {type}");
//         }
//     }
// }
