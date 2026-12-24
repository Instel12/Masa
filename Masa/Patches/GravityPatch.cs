using GorillaTag.Gravity;
using HarmonyLib;

namespace Masa.Patches
{
    [HarmonyPatch(typeof(MonkeGravityManager), "FixedUpdate")]
    public class GravityPatch
    {
        public static bool Enabled = false;

        static bool Prefix()
        {
            return !Enabled;
        }
    }
}
