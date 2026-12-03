// idk if gorilla tag even does like anything with your hwid but i guess other stuff might

using HarmonyLib;
using UnityEngine;

namespace Masa.Patches.Safety
{
    [HarmonyPatch(typeof(SystemInfo), "GetDeviceUniqueIdentifier")]
    class HWIDPatch
    {
        public static string HWID = null;

        static bool Prefix(ref string __result)
        {
            if (HWID == null)
            {
                HWID = System.Guid.NewGuid().ToString();
            }

            __result = HWID;
            return false;
        }
    }
}