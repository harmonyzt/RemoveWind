using System;
using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace RemoveWind.Patches
{
    public class MenuAmbientPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuEnvironmentAudioController), nameof(MenuEnvironmentAudioController.ApplyAmbient));
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !Plugin.RemoveMenuAmbience.Value;
        }
    }

    public class GuiAmbientPlayPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GUISounds), nameof(GUISounds.PlayAmbient));
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !Plugin.RemoveMenuAmbience.Value;
        }
    }

    public class MenuEnvInitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuEnvironmentAudioController), nameof(MenuEnvironmentAudioController.Initialize));
        }

        [PatchPostfix]
        private static void Postfix(MenuEnvironmentAudioController __instance)
        {
            if (!Plugin.RemoveMenuAmbience.Value)
                return;

            try
            {
                __instance._sounds?.StopAmbient(false);
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"Could not stop the menu ambient loop: {ex.Message}");
            }
        }
    }
}
