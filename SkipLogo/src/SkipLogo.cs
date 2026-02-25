using MelonLoader;

[assembly: MelonInfo(typeof(owd.SkipLogo.SkipLogo), "SkipLogo", "0.0.1", "orthwade")]
[assembly: MelonGame("SenseGames", "AILIMIT")]

namespace owd.SkipLogo
{
    internal class SkipLogo : MelonMod
    {
        internal static SkipLogo Instance;
        private HarmonyLib.Harmony _harmony;

        public override void OnInitializeMelon()
        {
            Instance = this;

            // PluginLogger.Init(this);
            // PluginLogger.LogInfo("Initialized!");


            _harmony = new HarmonyLib.Harmony("com.owd.AiLimit.SkipLogo");
            _harmony.PatchAll();
        }
    }
}