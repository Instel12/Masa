using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using Masa.Classes;
using Masa.Menu;
using Photon.Realtime;

namespace Masa.Mods
{
    public class Social
    {

        public static List<Dictionary<string, string>> BlockedUsers = new List<Dictionary<string, string>>();

        public static bool IsUserBlocked(string userID)
        {
            return BlockedUsers.Any(user => user["UserID"] == userID);
        }

        public static void BlockUser(Player player)
        {
            string blockedPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "BlockedUsers.txt");

            string userID = NetworkSystem.Instance.GetUserID(player.ActorNumber);
            string username = player.NickName;

            string blockedString = $"{userID}:{username}\n";

            File.AppendAllText(blockedPath, blockedString);

            LoadBlockedUsers();
            General.UpdateNameTags();
        }

        public static void UnblockUser(Player player)
        {
            string blockedPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "BlockedUsers.txt");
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
            string blockedPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "BlockedUsers.txt");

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

        public static bool BlockGunWait = false;
        public static void BlockUserGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!BlockGunWait) BlockUser(Data.Rig.Creator.GetPlayerRef());
                BlockGunWait = true;
            }
            else
            {
                BlockGunWait = false;
            }
        }

        public static void UnblockUserGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!BlockGunWait) UnblockUser(Data.Rig.Creator.GetPlayerRef());
                BlockGunWait = true;
            }
            else
            {
                BlockGunWait = false;
            }
        }

        public static bool SendPrefsWait = false;
        public static void SendPrefs()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!SendPrefsWait)
                {
                    string enabledPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "EnabledMods.txt");
                    string favoritesPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "FavoriteMods.txt");

                    UserNetworking.RaiseUserEvent("SendPrefs", new object[]
                    {
                        Data.Rig.Creator.ActorNumber,
                        File.ReadAllText(enabledPath),
                        File.Exists(favoritesPath) ? File.ReadAllText(favoritesPath) : ""
                    });
                }
                SendPrefsWait = true;
            }
            else
            {
                SendPrefsWait = false;
            }
        }

        public static void LoadPrefs(string enabled, string favorites)
        {
            string enabledPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "EnabledMods.txt");
            string favoritesPath = Path.Combine(Paths.GameRootPath, PluginInfo.Title, "FavoriteMods.txt");

            if (!File.Exists(favoritesPath)) File.Create(favoritesPath);

            File.WriteAllText(enabledPath, enabled);
            File.WriteAllText(favoritesPath, favorites);

            Main.LoadPrefs();
            Main.LoadFavorites();
        }
    }
}
