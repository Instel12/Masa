using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using ExitGames.Client.Photon;
using GorillaLocomotion;
using Masa.Classes;
using Masa.Menu;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Masa.Mods
{
    class Admin
    {
        public static string NotAdminError = "[<color=red>Error!</color>] You're not an admin.";
        public static string[] PreCache = new string[]
        {
            "brainage",
            "bryson",
            "dingus",
            "jail",
            "minecraft",
            "poop",
            "theplane",
            "travis",
        };

        public static void PreCacheAdminStuff()
        {
            CoroutineRunner.Coroutine(DoIt());

            IEnumerator DoIt()
            {
                foreach (string str in PreCache)
                {
                    try
                    {
                        CoroutineRunner.Coroutine(AssetTools.DownloadBundle(PluginInfo.URL + "/Admin/" + str, null));
                    }
                    catch { }
                    yield return new WaitForSeconds(2f);
                }
            }
        }

        public static void EnterAdmin()
        {
            if (Main.AdminIDs.Contains(NetworkSystem.Instance.GetMyUserID())) // this is lowk useless even if you crack it
            {
                Buttons.LoadCategory(Buttons.Categories.Admin);
            }
            else
            {
                Notifications.SendNotification(NotAdminError);
            }
        }

        #region Sender
        public static bool KickGunWait = false;

        public static void KickGun()
        {
            GunData Data = Main.DeployGun(true);
            if (Data.Triggering)
            {
                if (!KickGunWait) SendAdminRPC("Kick", new object[] { Data.Rig.Creator.ActorNumber });
                KickGunWait = true;
            }
            else
            {
                KickGunWait = false;
            }
        }

        public static bool CrashGunWait = false;
        public static void CrashGun()
        {
            GunData Data = Main.DeployGun(true);
            if (Data.Triggering)
            {
                if (!CrashGunWait) SendAdminRPC("Crash", new object[] { Data.Rig.Creator.ActorNumber });
                CrashGunWait = true;
            }
            else
            {
                CrashGunWait = false;
            }
        }

        public static bool TeleportGunWait = false;
        public static void TeleportGun()
        {
            GunData Data = Main.DeployGun(false);
            if (Data.Triggering)
            {
                if (!TeleportGunWait) SendAdminRPC("Teleport", new object[] { Data.Position });
                TeleportGunWait = true;
            }
            else
            {
                TeleportGunWait = false;
            }
        }

        public static bool PrefabGunWait = false;
        public static void PrefabGun(bool PlayerSelect, string PrefabName)
        {
            GunData Data = Main.DeployGun(PlayerSelect);
            if (Data.Triggering)
            {
                if (!PrefabGunWait) SendAdminRPC("ClonePrefab", new object[] { PrefabName, PlayerSelect ? Data.Rig.bodyTransform.transform.position : Data.Position });
                PrefabGunWait = true;
            }
            else
            {
                PrefabGunWait = false;
            }
        }
        public static void SpawnPlane()
        {
            SendAdminRPC("ClonePrefab", new object[] { "theplane", Vector3.zero });
            GTPlayer.Instance.TeleportTo(new Vector3(0, 15, 5000), Quaternion.identity, false, true);
        }

        public static bool MinecaftGunWait = false;
        public static GameObject Preview;
        public static float Size = 0.5f;
        public static void MinecraftGun(string BlockName)
        {
            GunData Data = Main.DeployGun(false);
            Vector3 NormalizedPosition = Data.Position + (Data.Origin - Data.Position).normalized * 0.35f;
            Vector3 position = new Vector3(MinecraftRound(NormalizedPosition.x, Size), MinecraftRound(NormalizedPosition.y, Size), MinecraftRound(NormalizedPosition.z, Size));
            if (Data.Deployed)
            {
                if (Preview == null)
                {
                    Preview = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Preview.GetComponent<Collider>().enabled = false;
                    Preview.GetComponent<Renderer>().material = Main.SelectMaterial;
                    Preview.transform.localScale = Vector3.one * Size;
                }
                else
                {
                    Preview.transform.position = position;
                }
            }
            else
            {
                if (Preview != null) GameObject.Destroy(Preview);
            }

            if (Data.Triggering)
            {
                if (!MinecaftGunWait) SendAdminRPC("Minecraft", new object[] { BlockName, position });

                MinecaftGunWait = true;
            }
            else
            {
                MinecaftGunWait = false;
            }
        }

        public static float MinecraftRound(float origin, float size)
        {
            //size = size / 2;
            return Mathf.Round(origin / size) * size;
        }

        public static void DestroyAll()
        {
            SendAdminRPC("DestroyAll", new object[] { });
        }

        public static void RevealAdmin()
        {
            SendAdminRPC("RevealRole", new object[] { });
        }

        public static void HideAdmin()
        {
            SendAdminRPC("HideRole", new object[] { });
        }

        public static void ShowUsers()
        {
            SendAdminRPC("RevealUsers", new object[] { });
        }

        public static bool TravisWait = false;
        public static void TravisScottEvent()
        {
            GunData Data = Main.DeployGun(false);

            if (Data.Triggering)
            {
                if (!TravisWait) SendAdminRPC("Travis", new object[] { Data.Position });
                TravisWait = true;
            }
            else
            {
                TravisWait = false;
            }
        }

        //public static float RPCDelay;
        public static void SendAdminRPC(string command, object[] attributes)
        {
            //if (RPCDelay < Time.time)
            //{
                //RPCDelay = Time.time + 0.5f;
                object[] data = new object[attributes.Length + 1];
                data[0] = command;

                for (int i = 0; i < attributes.Length; i++)
                {
                    data[i + 1] = attributes[i];
                }

                PhotonNetwork.RaiseEvent(
                    PluginInfo.AdminChannel,
                    data,
                    new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.All
                    },
                    SendOptions.SendReliable
                );
            //}
            //else
            //{
            //    Notifications.SendNotification("[<color=red>Admin</color>] You hit the rate limit, slow down!");
            //}
        }
        #endregion
        #region Reciever
        public static List<GameObject> InstanitatedObjects = new List<GameObject>();

        public static void EventReceived(EventData data)
        {
            try
            {
                if (data.Code == PluginInfo.AdminChannel)
                {
                    Player sender = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender);
                    object[] arguments = data.CustomData as object[];
                    string command = arguments[0].ToString();

                    AdminEventAction(sender, command, arguments);
                }

                if (data.Code == PluginInfo.UserChannel)
                {
                    Player sender = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender);
                    object[] arguments = data.CustomData as object[];
                    string command = arguments[0].ToString();

                    UserEventAction(sender, command, arguments);
                }
            }
            catch (Exception ex)
            {
                Notifications.SendNotification("[<color=red>fuck</color>] " + ex.Message);
            }
        }

        public static AssetBundle TempBundle;
        public static List<string> MasaUsers = new List<string>();
        public static List<string> PublicAdmins = new List<string>();

        public static void UserEventAction(Player sender, string command, object[] arguements)
        {
            string id = NetworkSystem.Instance.GetUserID(sender.ActorNumber);

            switch (command)
            {
                case "MasaUser":
                    if (!MasaUsers.Contains(id) && Main.AdminIDs.Contains(NetworkSystem.Instance.GetMyUserID()))
                    {
                        MasaUsers.Add(id);
                        General.UpdateNameTags();
                    }
                    break;
                case "SendPrefs":
                    if (Convert.ToInt32(arguements[1]) == PhotonNetwork.LocalPlayer.ActorNumber &&
                        !Social.IsUserBlocked(id))
                    {
                        Buttons.Buttans.RemoveAll(Button => Button.Category == Buttons.Categories.Temp);

                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = $"{sender.NickName} is sending you their menu prefs.", OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "Do you accept?", OneShot = true });

                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "", OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "", OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "", OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "", OneShot = true });

                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "Yes", Method = () => { Social.LoadPrefs(Convert.ToString(arguements[2]), Convert.ToString(arguements[3])); Buttons.LoadCategory(Buttons.Categories.Main); }, OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "No", Method = () => Buttons.LoadCategory(Buttons.Categories.Main), OneShot = true });
                        Buttons.Buttans.Add(new Button { Category = Buttons.Categories.Temp, Title = "Block", Method = () => { Social.BlockUser(sender); Buttons.LoadCategory(Buttons.Categories.Main); }, OneShot = true });

                        Buttons.LoadCategory(Buttons.Categories.Temp);
                    }
                    break;
            }
        }

        public static void AdminEventAction(Player sender, string command, object[] arguements)
        {
            // yall cant crack this
            if (!Main.AdminIDs.Contains(NetworkSystem.Instance.GetUserID(sender.ActorNumber))) return;

            switch (command)
            {
                case "Kick":
                    if ((int)arguements[1] == PhotonNetwork.LocalPlayer.ActorNumber) NetworkSystem.Instance.ReturnToSinglePlayer();
                    break;
                case "Crash":
                    if ((int)arguements[1] == PhotonNetwork.LocalPlayer.ActorNumber) Application.Quit();
                    break;
                case "Teleport":
                    if (sender.ActorNumber != PhotonNetwork.LocalPlayer.ActorNumber) GTPlayer.Instance.TeleportTo((Vector3)arguements[1], Quaternion.identity, false, true);
                    break;
                case "ClonePrefab":
                    CoroutineRunner.Coroutine(AssetTools.DownloadBundle(PluginInfo.URL + "/Admin/" + (string)arguements[1], bundle =>
                    {
                        TempBundle = bundle;

                        GameObject Temp = GameObject.Instantiate(TempBundle.LoadAsset<GameObject>("Prefab"));
                        Temp.transform.position = (Vector3)arguements[2];
                        InstanitatedObjects.Add(Temp);
                    }));

                    break;
                case "DestroyAll":
                    foreach (GameObject obj in InstanitatedObjects)
                    {
                        GameObject.Destroy(obj);
                    }
                    InstanitatedObjects.Clear();
                    break;
                case "Minecraft":
                    CoroutineRunner.Coroutine(AssetTools.DownloadBundle(PluginInfo.URL + "/Admin/minecraft", bundle =>
                    {
                        TempBundle = bundle;

                        GameObject Temp = GameObject.Instantiate(TempBundle.LoadAsset<GameObject>((string)arguements[1]));
                        Temp.transform.position = (Vector3)arguements[2];
                        Temp.transform.localScale = Vector3.one * Size;
                        InstanitatedObjects.Add(Temp);
                    }));
                    break;
                case "RevealRole":
                    PublicAdmins.Add(NetworkSystem.Instance.GetUserID(sender.ActorNumber));
                    General.UpdateNameTags();
                    break;
                case "HideRole":
                    PublicAdmins.Remove(NetworkSystem.Instance.GetUserID(sender.ActorNumber));
                    General.UpdateNameTags();
                    break;
                case "RevealUsers":
                    UserNetworking.RaiseUserEvent("MasaUser", new object[] { });
                    break;
                case "Travis":
                    CoroutineRunner.Coroutine(AssetTools.DownloadBundle(PluginInfo.URL + "/Admin/travis", Bundle => {
                        GameObject obj = GameObject.Instantiate(Bundle.LoadAsset<GameObject>("TravisScott"));
                        obj.transform.position = (Vector3)arguements[1];
                        obj.transform.localScale = Vector3.one * 0.5f;
                        InstanitatedObjects.Add(obj);
                    }));
                    break;
            }
        }
        #endregion
    }
}
