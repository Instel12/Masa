using HarmonyLib;
using Masa.Menu;
using Masa.Mods;
using UnityEngine;
using Players = Masa.Mods.Players;

namespace Masa.Patches
{
    [HarmonyPatch(typeof(VRRig), nameof(VRRig.SetNameTagText))]
    class NameTagPatch
    {
        static bool Prefix(string name, VRRig __instance)
        {
            string nameBuilder = name;
            string id = NetworkSystem.Instance.GetUserID(__instance.Creator.ActorNumber);

            if (Admin.PublicAdmins.Contains(id))
            {
                if (Main.OwnerIDs.Contains(id)) nameBuilder += $"\n<color=grey>[{Main.WaveColor(Color.black, Color.yellow, "Masa Owner")}]</color>";
                else if (Main.AdminIDs.Contains(id)) nameBuilder += $"\n<color=grey>[{Main.WaveColor(Color.black, Color.red, "Masa Admin")}]</color>";
            }
            else if (Admin.MasaUsers.Contains(id)) nameBuilder += $"\n<color=grey>[{Main.WaveColor(Color.black, Color.darkGray, "Masa User")}]</color>";

            if (Players.IsUserBlocked(NetworkSystem.Instance.GetUserID(__instance.Creator.ActorNumber))) nameBuilder += "\n<color=grey>[<color=red>Blocked</color>]</color>";

            __instance.playerText1.text = nameBuilder;
            return false;
        }
    }
}
