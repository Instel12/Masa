using HarmonyLib;
using Masa.Menu;
using Photon.Pun;

namespace Masa.Patches.Safety
{
    [HarmonyPatch(typeof(MonkeAgent), nameof(MonkeAgent.SendReport))]
    static class AnticheatPatch
    {
        public static int AntiCheatAction = 0;
        // 0 nothing
        // 1 self
        // 2 others
        // 3 all

        static bool Prefix(string susReason, string susId, string susNick)
        {
            if (susReason.ToLower() != "empty rig")
            {
                if (AntiCheatAction == 1 && susId == PhotonNetwork.LocalPlayer.UserId) Notifications.SendNotification($"[<color=red>Anti Cheat</color>] You have been reported for {susReason}.");
                if (AntiCheatAction == 2 && susId != PhotonNetwork.LocalPlayer.UserId) Notifications.SendNotification($"[<color=red>Anti Cheat</color>] {susNick} has been reported for {susReason}.");
                if (AntiCheatAction == 3) Notifications.SendNotification($"[<color=red>Anti Cheat</color>] {susNick} has been reported for {susReason}.");
            }

            return false;
        }
    }
}