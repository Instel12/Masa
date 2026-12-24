using HarmonyLib;

namespace Masa.Bootstrap
{
    public class SharpMonoInjector
    {
        public static void Load()
        {
            new Harmony(PluginInfo.GUID).PatchAll();
        }
    }
}