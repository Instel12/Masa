using HarmonyLib;

namespace Masa.Patches.Safety
{
    [HarmonyPatch(typeof(GorillaTelemetry), nameof(GorillaTelemetry.EnqueueTelemetryEvent))]
    class TelementaryPatch
    {
        static bool Prefix()
        {
            return false;
        }
    }
}
