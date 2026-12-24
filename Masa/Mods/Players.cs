using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Masa.Classes;
using Masa.Menu;
using Photon.Pun;
using Photon.Realtime;

namespace Masa.Mods
{
    public class Players
    {

        public static List<Dictionary<string, string>> BlockedUsers = new List<Dictionary<string, string>>();

        public static bool IsUserBlocked(string userID)
        {
            return BlockedUsers.Any(user => user["UserID"] == userID);
        }

        public static void BlockUser(Player player)
        {
            string blockedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "BlockedUsers.txt");

            string userID = NetworkSystem.Instance.GetUserID(player.ActorNumber);
            string username = player.NickName;

            string blockedString = $"{userID}:{username}\n";

            File.AppendAllText(blockedPath, blockedString);

            LoadBlockedUsers();
            General.UpdateNameTags();
        }

        public static void UnblockUser(Player player)
        {
            string blockedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "BlockedUsers.txt");
            string userID = NetworkSystem.Instance.GetUserID(player);

            BlockedUsers.RemoveAll(user => user["UserID"] == userID);

            string blockedString = "";

            foreach (Dictionary<string, string> user in BlockedUsers)
            {
                blockedString += $"{user["UserID"]}:{user["Username"]}\n";
            }

            File.WriteAllText(blockedPath, blockedString);
            General.UpdateNameTags();
        }

        public static void LoadBlockedUsers()
        {
            string blockedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "BlockedUsers.txt");

            BlockedUsers.Clear();

            if (!File.Exists(blockedPath)) File.Create(blockedPath).Close();

            foreach (string line in File.ReadAllLines(blockedPath))
            {
                string[] split = line.Split(':');

                BlockedUsers.Add(new Dictionary<string, string>
                {
                    { "UserID", split[0] },
                    { "Username", split[1] }
                });
            }
        }

        public static void SendPrefs(Player player)
        {
            string enabledPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "EnabledMods.txt");
            string favoritesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "FavoriteMods.txt");

            UserNetworking.RaiseUserEvent("SendPrefs", new object[]
            {
                player.ActorNumber,
                File.ReadAllText(enabledPath),
                File.Exists(favoritesPath) ? File.ReadAllText(favoritesPath) : ""
            });
        }

        public static void LoadPrefs(string enabled, string favorites)
        {
            string enabledPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "EnabledMods.txt");
            string favoritesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginInfo.Title, "FavoriteMods.txt");

            if (!File.Exists(favoritesPath)) File.Create(favoritesPath);

            File.WriteAllText(enabledPath, enabled);
            File.WriteAllText(favoritesPath, favorites);

            Main.LoadPrefs();
            Main.LoadFavorites();
        }

        public static void RefreshPlayerList()
        {
            if (Buttons.CurrentCategory == Buttons.Categories.Players)
            {
                Buttons.Buttans.RemoveAll(button => button.Category == Buttons.Categories.Players);

                Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Players, Title = "Exit", Description = "Returns to the main menu.", OneShot = true, Method = () => Buttons.LoadCategory(Buttons.Categories.Main) });

                foreach (Player player in PhotonNetwork.PlayerList)
                {
                    Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Players, Title = player.NickName, Description = "Returns to the main menu.", OneShot = true, Method = () => InspectPlayer(player) });
                }

                Main.RefreshMods();
            }
        }

        public static void InspectPlayer(Player player)
        {
            Buttons.Buttans.RemoveAll(button => button.Category == Buttons.Categories.Temp);
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "Exit", Description = "Returns to the player list.", OneShot = true, Method = () => { Buttons.LoadCategory(Buttons.Categories.Players); RefreshPlayerList(); } });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Block {player.NickName}", Description = "Blocks this user from sending events in the Masa event channel.", OneShot = true, Method = () => BlockUser(player) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Unblock {player.NickName}", Description = "Unblocks this user from sending events in the Masa events channel.", OneShot = true, Method = () => UnblockUser(player) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Send Prefs to {player.NickName}", Description = "Sends your enabled and favorite mods to this user.", OneShot = true, Method = () => SendPrefs(player) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Copy {player.NickName}", Description = "Makes your rig copy this player's rig.", OneShot = false, Method = () => Fun.CopyRig(player.Rig()), DisableMethod = () => VRRig.LocalRig.enabled = true });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Ejaculate {player.NickName}", Description = "Ya know.", OneShot = false, Method = () => Fun.CumRig(player.Rig()), DisableMethod =() => VRRig.LocalRig.enabled = true });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s ID", Description = "Narrates the player's user ID.", OneShot = true, Method = () => Fun.NarrateID(player.Rig()) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s Color", Description = "Narrates the player's color code.", OneShot = true, Method = () => Fun.NarrateColor(player.Rig()) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s Turn", Description = "Narrates the player's turn settings.", OneShot = true, Method = () => Fun.NarrateTurn(player.Rig()) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s Creation Date", Description = "Narrates when the player's account was created.", OneShot = true, Method = () => Fun.NarrateCreationDate(player.Rig()) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s Estimated Birthday", Description = "Narrates when the player's account was created.", OneShot = true, Method = () => Fun.NarrateBirthday(player.Rig()) });
            Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"Narrate {player.NickName}'s Owned Cosmetics", Description = "Narrates the player's owned cosmetics.", OneShot = true, Method = () => Fun.NarrateCosmetics(player.Rig()) });
            Buttons.LoadCategory(Buttons.Categories.Temp);
            Main.SpectatingRig = player.Rig();
        }
    }
}
