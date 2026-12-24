using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Masa.Classes;
using UnityEngine;

namespace Masa.Menu
{
    class Boards
    {
        public static Material BoardMaterial;

        public static void CheckMaterial()
        {
            if (BoardMaterial == null) BoardMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        }

        public static GameObject FindLeaderboard(string room, int index = 8)
        {
            CheckMaterial();

            List<GameObject> boards = GameObject.Find(room).transform.Cast<Transform>().Select(x => x.gameObject).Where(x => x != null && x.name.Contains("UnityTempFile")).ToList();
            return boards[index];
        }

        public static void InitBoards()
        {
            FindLeaderboard("Environment Objects/LocalObjects_Prefab/TreeRoom").GetComponent<Renderer>().sharedMaterial = BoardMaterial;
            FindLeaderboard("Environment Objects/LocalObjects_Prefab/Forest", 7).GetComponent<Renderer>().sharedMaterial = BoardMaterial; // its 7 cause chistmas
        }

        public static void UpdateBoards()
        {
            CheckMaterial();
            BoardMaterial.color = GradientManager.GetColor();
        }

        [HarmonyPatch(typeof(JoinTriggerUI), nameof(JoinTriggerUI.SetState))]
        class JoinTriggerUIBoardPatch
        {
            static void Postfix(JoinTriggerUI __instance)
            {
                CheckMaterial();
                MeshRenderer rend = PrivateManager.GetField<MeshRenderer>(__instance, "screenBGRenderer");
                if (rend != null) rend.sharedMaterial = BoardMaterial;
            }
        }

        [HarmonyPatch(typeof(GorillaComputerTerminal), "Init")]
        class GorillaComputerTerminalBoardInitPatch // i had to be high to call it this
        {
            static void Postfix(GorillaComputerTerminal __instance)
            {
                CheckMaterial();
                __instance.monitorMesh.sharedMaterial = BoardMaterial;
            }
        }

        [HarmonyPatch(typeof(GorillaComputerTerminal), "OnMaterialsChanged")]
        class GorillaComputerTerminalBoardInitUpdate
        {
            static bool Prefix(GorillaComputerTerminal __instance)
            {
                CheckMaterial();
                __instance.monitorMesh.sharedMaterial = BoardMaterial;
                return false;
            }
        }
    }
}
