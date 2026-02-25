// using MelonLoader;

// namespace owd.SkipLogo
// {
//     /// <summary>
//     /// Centralized logger for the SkipLogo plugin (MelonLoader version).
//     /// </summary>
//     public static class PluginLogger
//     {
//         private const string PluginName = "SkipLogo";
//         private static MelonLogger.Instance _logger;

//         /// <summary>
//         /// Must be called once from your MelonMod OnInitializeMelon().
//         /// </summary>
//         public static void Init(MelonMod mod)
//         {
//             if (_logger == null)
//                 _logger = mod.LoggerInstance;
//         }

//         private static bool IsEnabled()
//         {
//             return true;
//         }

//         public static void LogInfo(string message)
//         {
//             if (!IsEnabled() || _logger == null)
//                 return;

//             _logger.Msg(message);
//         }

//         public static void LogWarning(string message)
//         {
//             if (!IsEnabled() || _logger == null)
//                 return;

//             _logger.Warning(message);
//         }

//         public static void LogError(string message)
//         {
//             if (!IsEnabled() || _logger == null)
//                 return;

//             _logger.Error(message);
//         }
//     }
// }