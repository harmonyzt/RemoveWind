using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using RemoveWind.Patches;

namespace RemoveWind
{
    [BepInPlugin("com.harmonyzt.RemoveWind", "Remove Menu Ambience", "1.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;
        public static ConfigEntry<bool> RemoveMenuAmbience;

        public override void Load()
        {
            LogSource = Log;

            RemoveMenuAmbience = Config.Bind("General", "Remove Menu Ambience", true, "Stops the menu ambience");

            new MenuAmbientPatch().Enable();
            new GuiAmbientPlayPatch().Enable();
            new MenuEnvInitPatch().Enable();

            LogSource.LogInfo("Remove Wind is loaded");
        }

        public override bool Unload()
        {
            return true;
        }
    }
}
