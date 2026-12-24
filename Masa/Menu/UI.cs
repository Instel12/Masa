using GorillaNetworking;
using Masa.Classes;
using UnityEngine;
using UnityEngine.InputSystem;
using GorillaLocomotion;

namespace Masa.Menu
{
    class UI : MonoBehaviour
    {
        public static UI Instance;
        void Awake() => Instance = this;

        public static string String = PluginInfo.Title;
        public static bool Enabled = true;

        public static Rect WindowPosition = new Rect(5, 5, 500, 250);

        public static bool LegacyGUI = false;

        void Legacy()
        {
            GUI.Box(new Rect(5, 5, 250, 100), PluginInfo.Title);
            String = GUI.TextField(new Rect(10, 25, 240, 20), String);
            if (GUI.Button(new Rect(10, 50, 240, 20), "Join Room")) PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(String, JoinType.Solo);
            if (GUI.Button(new Rect(10, 75, 240, 20), "Set Name")) Main.SetName(String);

            GUI.skin.label.alignment = TextAnchor.LowerRight;
            GUI.Label(new Rect(5, 5, Screen.width - 10, Screen.height - 10), "Press [F] to open the menu without a headset.\nPress [Right Alt] to toggle this UI.");
        }

        void OnGUI()
        {
            if (!Enabled) return;

            if (Buttons.Buttans[Buttons.GetIndex("Legacy UI")].Enabled) Legacy();
            else NewUI();

            GUI.skin.label.alignment = TextAnchor.LowerLeft;
            string tempNotifications = "";
            foreach (Notifications.Notification noti in Notifications.Notifications_)
            {
                tempNotifications += "\n" + noti.Message;
            }
            GUI.Label(new Rect(5, 5, Screen.width - 10, Screen.height - 10), tempNotifications);
        }

        void NewUI()
        {
            GUI.backgroundColor = GradientManager.GetColor();
            WindowPosition = GUI.Window(0, WindowPosition, DrawWindow, PluginInfo.Title + " GUI");
        }

        enum Categories
        {
            Welcome,
            Utils,
            Mods
        }

        Categories Category = Categories.Welcome;
        Vector2 scroll = Vector2.zero;

        void DrawWindow(int windowID)
        {
            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.Width(120));

            if (GUILayout.Button("Utils"))
            {
                Category = Categories.Utils;
                Main.PlayOneShot2D(GTPlayer.Instance.materialData[66].audio);
            }
            if (GUILayout.Button("Mods"))
            {
                Category = Categories.Mods;
                Main.PlayOneShot2D(GTPlayer.Instance.materialData[66].audio);
            }

            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));

            if (Category == Categories.Welcome)
            {
                GUI.skin.label.alignment = TextAnchor.UpperLeft;
                GUILayout.Label($"Thank you for using {PluginInfo.Title}!");
                GUILayout.Label("Press [F] to emulate the VR menu.\nPress [Right Alt] to toggle this UI.");
                GUILayout.Label($"Menu Status: {Main.MenuStatus}");

            }
            else if (Category == Categories.Utils)
            {
                String = GUILayout.TextField(String);
                if (GUILayout.Button("Join Room"))
                {
                    PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(String, JoinType.Solo);
                    Main.PlayOneShot2D(GTPlayer.Instance.materialData[66].audio);
                }
                if (GUILayout.Button("Set Name"))
                {
                    Main.SetName(String);
                    Main.PlayOneShot2D(GTPlayer.Instance.materialData[66].audio);
                }
            }
            else if (Category == Categories.Mods)
            {
                scroll = GUILayout.BeginScrollView(scroll);

                foreach (Button button in Buttons.Buttans)
                {
                    if (button.Category == Buttons.CurrentCategory)
                    {
                        GUI.backgroundColor = button.Enabled ? GradientManager.EnbaledColor : GradientManager.DisabledColor;
                        
                        if (GUILayout.Button(button.Title))
                        {
                            Main.PlayOneShot2D(GTPlayer.Instance.materialData[66].audio);

                            if (button.OneShot)
                            {
                                Notifications.SendNotification($"[<color=blue>One Shot</color>] {button.Title} - {button.Description}");
                                button.Method?.Invoke();
                                button.EnableMethod?.Invoke();
                            }
                            else
                            {
                                button.Enabled = !button.Enabled;
                                if (!button.Enabled)
                                {
                                    Notifications.SendNotification($"[<color=red>Disabled</color>] {button.Title} - {button.Description}");
                                    button.DisableMethod?.Invoke();
                                }
                                else
                                {
                                    Notifications.SendNotification($"[<color=green>Enabled</color>] {button.Title} - {button.Description}");
                                    button.EnableMethod?.Invoke();
                                }
                            }

                            Main.SavePrefs(false);
                        }
                    }
                }

                GUI.backgroundColor = Color.white;

                GUILayout.EndScrollView();
            }

            GUILayout.EndVertical();

            GUILayout.EndHorizontal();

            GUI.DragWindow();
        }

        void Update()
        {
            if (Keyboard.current[Key.RightAlt].wasPressedThisFrame) Enabled = !Enabled;
        }
    }
}
