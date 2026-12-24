using Masa.Classes;
using Masa.Menu;
using UnityEngine;
using GorillaLocomotion;
using Photon.Pun;
using UnityEngine.InputSystem;
using GorillaTagScripts;
using UnityEngine.Networking;
using System;
using Random = UnityEngine.Random;
using System.Collections;
using System.Collections.Generic;
using GorillaNetworking;
using System.Runtime.CompilerServices;
using PlayFab.MultiplayerModels;
using static UnityEngine.Analytics.IAnalytic;

namespace Masa.Mods
{
    class Fun
    {
        public static VRRig CopyingRig = null;
        public static void CopyPlayer()
        {
            GunData Data = Main.DeployGun(true);
            if (Data.Deployed)
            {
                if (Data.Triggering) CopyingRig = Data.Rig;
            }
            else
            {
                CopyingRig = null;
            }

            if (CopyingRig != null)
            {
                CopyRig(CopyingRig);
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        public static void CopyRig(VRRig rig)
        {
            VRRig.LocalRig.enabled = false;

            VRRig.LocalRig.transform.position = rig.syncPos;
            VRRig.LocalRig.transform.rotation = rig.syncRotation;

            VRRig.LocalRig.leftHand.rigTarget.transform.position = rig.leftHand.rigTarget.transform.position;
            VRRig.LocalRig.rightHand.rigTarget.transform.position = rig.rightHand.rigTarget.transform.position;

            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = rig.leftHand.rigTarget.transform.rotation;
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = rig.rightHand.rigTarget.transform.rotation;

            VRRig.LocalRig.leftIndex.calcT = rig.leftIndex.calcT;
            VRRig.LocalRig.leftMiddle.calcT = rig.leftMiddle.calcT;
            VRRig.LocalRig.leftThumb.calcT = rig.leftThumb.calcT;

            VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
            VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
            VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

            VRRig.LocalRig.rightIndex.calcT = rig.rightIndex.calcT;
            VRRig.LocalRig.rightMiddle.calcT = rig.rightMiddle.calcT;
            VRRig.LocalRig.rightThumb.calcT = rig.rightThumb.calcT;

            VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
            VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
            VRRig.LocalRig.rightThumb.LerpFinger(1f, false);

            VRRig.LocalRig.head.rigTarget.transform.rotation = rig.head.rigTarget.transform.rotation;
        }

        public static bool GhostWait;
        public static bool InGhost;
        public static void GhostMonke()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton && !GhostWait)
            {
                GhostWait = true;
                InGhost = !InGhost;
            }
            else if (!ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GhostWait = false;
            }

            VRRig.LocalRig.enabled = !InGhost;
        }

        public static bool InvisWait;
        public static bool InInvis;
        public static void InvisMonke()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton && !InvisWait)
            {
                InvisWait = true;
                InInvis = !InInvis;
            }
            else if (!ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                InvisWait = false;
            }

            VRRig.LocalRig.enabled = !InInvis;
            if (InInvis) VRRig.LocalRig.transform.position = Vector3.one * 9999f;
        }

        public static float UnLagTime;
        public static void FakeLag()
        {
            VRRig.LocalRig.enabled = false;
            if (UnLagTime < Time.time)
            {
                VRRig.LocalRig.enabled = true;
                UnLagTime += 0.5f;
            }
        }

        public static void Tracers()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig.Creator.ActorNumber != PhotonNetwork.LocalPlayer.ActorNumber)
                {
                    LineRenderer rend = new GameObject().AddComponent<LineRenderer>();
                    rend.SetPosition(0, GTPlayer.Instance.LeftHand.controllerTransform.position);
                    rend.SetPosition(1, rig.headMesh.transform.position);
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.startWidth = 0.025f;
                    rend.endWidth = 0.025f;
                    rend.startColor = rig.playerColor;
                    rend.endColor = rig.playerColor;
                    GameObject.Destroy(rend, Time.deltaTime); // maybe it's ugly but it woks
                }
            }
        }

        public static void InfectionTracers()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig.Creator.ActorNumber != PhotonNetwork.LocalPlayer.ActorNumber)
                {
                    LineRenderer rend = new GameObject().AddComponent<LineRenderer>();
                    rend.SetPosition(0, GTPlayer.Instance.LeftHand.controllerTransform.position);
                    rend.SetPosition(1, rig.headMesh.transform.position);
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.startWidth = 0.025f;
                    rend.endWidth = 0.025f;
                    Color clr = Main.IsTagged(rig) ? Color.red : Color.green;
                    rend.startColor = clr;
                    rend.endColor = clr;
                    GameObject.Destroy(rend, Time.deltaTime); // maybe it's ugly but it woks
                }
            }
        }


        public static void Punch()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig != VRRig.LocalRig)
                {
                    VelocityTracker leftTracker = rig.leftHandTransform.GetComponent<VelocityTracker>();
                    if (leftTracker == null) leftTracker = rig.leftHandTransform.gameObject.AddComponent<VelocityTracker>();

                    VelocityTracker rightTracker = rig.rightHandTransform.GetComponent<VelocityTracker>();
                    if (rightTracker == null) rightTracker = rig.rightHandTransform.gameObject.AddComponent<VelocityTracker>();

                    Vector3 leftVelocity = leftTracker.GetVelocity();
                    Vector3 rightVelocity = rightTracker.GetVelocity();

                    if (Vector3.Distance(rig.leftHandTransform.position, GTPlayer.Instance.headCollider.transform.position) < 0.25f)
                    {
                        GTPlayer.Instance.playerRigidBody.linearVelocity += leftVelocity.normalized * 10f;
                    }

                    if (Vector3.Distance(rig.rightHandTransform.position, GTPlayer.Instance.headCollider.transform.position) < 0.25f)
                    {
                        GTPlayer.Instance.playerRigidBody.linearVelocity += rightVelocity.normalized * 10f;
                    }
                }
            }
        }

        public static void FishHands()
        {
            GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.leftHandTransform.position;
            GTPlayer.Instance.GetControllerTransform(false).transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;

            GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.rightHandTransform.position;
            GTPlayer.Instance.GetControllerTransform(true).transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
        }


        public static void NoFingerMovement()
        {
            VRRig.LocalRig.leftIndex.calcT = 1f;
            VRRig.LocalRig.leftMiddle.calcT = 1f;
            VRRig.LocalRig.leftThumb.calcT = 1f;
            VRRig.LocalRig.rightIndex.calcT = 1f;
            VRRig.LocalRig.rightMiddle.calcT = 1f;
            VRRig.LocalRig.rightThumb.calcT = 1f;
            VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
            VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
            VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
            VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
            VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
            VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
        }

        public static void FixHead() => VRRig.LocalRig.head.trackingRotationOffset = Vector3.zero;

        public static float SpinSpeed = 500f;
        public static void SpinHead(string axis)
        {
            if (axis == "x") VRRig.LocalRig.head.trackingRotationOffset.x = Time.time * SpinSpeed;
            else if (axis == "y") VRRig.LocalRig.head.trackingRotationOffset.y = Time.time * SpinSpeed;
            else if (axis == "z") VRRig.LocalRig.head.trackingRotationOffset.z = Time.time * SpinSpeed;
        }

        public static void SpazHead()
        {
            VRRig.LocalRig.head.trackingRotationOffset.x = Random.Range(0, 360);
            VRRig.LocalRig.head.trackingRotationOffset.y = Random.Range(0, 360);
            VRRig.LocalRig.head.trackingRotationOffset.z = Random.Range(0, 360);
        }

        public static float HandTapDelay;
        public static void PlayHandTap(int index)
        {
            if (HandTapDelay < Time.time)
            {
                HandTapDelay = Time.time + 0.15f;
                if (NetworkSystem.Instance.InRoom)
                {
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, index, false, 1f);
                    Safety.FlushRPCs();
                }
                else
                {
                    VRRig.LocalRig.PlayHandTapLocal(index, false, 1f);
                }
            }
        }

        public static void SoundSpam(int index)
        {
            if (NetworkSystem.Instance.InRoom)
            {
                if (ControllerInputPoller.instance.rightGrab || Keyboard.current.eKey.isPressed)
                {
                    PlayHandTap(index);
                }
            }
        }

        public static void RandomSpam()
        {
            SoundSpam(Random.Range(0, GTPlayer.Instance.materialData.Count));
        }

        public static void Slap() // 338
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                if (rig != VRRig.LocalRig)
                {
                    if (Vector3.Distance(rig.headConstraint.transform.position, GTPlayer.Instance.LeftHand.controllerTransform.position) < 0.3f &&
                        Vector3.Distance(rig.headConstraint.transform.position, GTPlayer.Instance.RightHand.controllerTransform.position) < 0.3f)
                    {
                        PlayHandTap(338);
                    }
                }
            }
        }

        public static void SetupEverySoundSpam()
        {
            for (int i = 0; i < GTPlayer.Instance.materialData.Count; i++)
            {
                int index = i;
                Buttons.Buttans.Add(new Button { Category = Buttons.Categories.EverySound, Title = $"Sound Spam [<color=grey>{GTPlayer.Instance.materialData[index].matName}</color>]", Method = () => SoundSpam(index) });
            }

            Main.RefreshMods();
        }

        //public static float DoorDelay;
        public static void OpenNaNoor(bool opened)
        {
            //if (DoorDelay < Time.time)
            //{
            //    DoorDelay = Time.time + 0.15f;
                GameObject.Find("Environment Objects/LocalObjects_Prefab/CityToBasement/DungeonEntrance/DungeonDoor_Prefab").GetComponent<PhotonView>().RPC("ChangeDoorState", RpcTarget.AllViaServer, opened ? GTDoor.DoorState.Opening : GTDoor.DoorState.Closing);
                Safety.FlushRPCs();
            //}
        }

        public static bool DoorState = false;
        public static void OpenNaNoorSpam()
        {
            //if (DoorDelay < Time.time)
            //{
                DoorState = !DoorState;
                OpenNaNoor(DoorState);
            //}
        }

        public static float SplashDelay = 0f;
        public static void SplashWater(Vector3 position, Quaternion rotaion, float size, bool big)
        {
            if (NetworkSystem.Instance.InRoom)
            {
                if (SplashDelay < Time.time)
                {
                    SplashDelay = Time.time + 0.15f;
                    if (Vector3.Distance(position, GTPlayer.Instance.headCollider.transform.position) > 3f)
                    {
                        VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = position - Vector3.up;
                    }
                    else
                    {
                        VRRig.LocalRig.enabled = true;
                    }

                    //Vector3 splashPosition, Quaternion splashRotation, float splashScale, float boundingRadius, bool bigSplash, bool enteringWater
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", RpcTarget.All, position, rotaion, size, size, big, false);
                    Safety.FlushRPCs();
                }
            }
        }

        public static void SplashHands()
        {
            bool big = Random.Range(0, 1) == 1;
            if (ControllerInputPoller.instance.leftGrab) SplashWater(GTPlayer.Instance.LeftHand.controllerTransform.position, GTPlayer.Instance.LeftHand.controllerTransform.rotation, 5, big);
            if (ControllerInputPoller.instance.rightGrab) SplashWater(GTPlayer.Instance.RightHand.controllerTransform.position, GTPlayer.Instance.RightHand.controllerTransform.rotation, 5, big);
        }

        public static void Cum(bool me)
        {
            VRRig rig;

            if (me) rig = VRRig.LocalRig;
            else
            {
                GunData Data = Main.DeployGun(true);
                if (Data.Triggering) rig = Data.Rig;
                else rig = null;
            }

            if (rig != null) CumRig(rig);
        }

        public static void CumRig(VRRig rig)
        {
            SplashWater(rig.transform.position - rig.transform.up * 0.4f + rig.transform.forward * 0.15f, Quaternion.identity, 5, Random.Range(0, 1) == 1);
        }

        public static void SplashGun()
        {
            GunData data = Main.DeployGun(false);
            if (data.Triggering) SplashWater(data.Position, Quaternion.identity, 5, Random.Range(0, 1) == 1);
        }

        public static void Rainbow()
        {
            Main.SetColor(Color.HSVToRGB((Time.time / 5) % 1, 1, 1));
        }

        public static void TeleportBug(Vector3 position, Quaternion rotation)
        {
            ThrowableBug bug = GameObject.Find("Floating Bug Holdable").GetComponent<ThrowableBug>();

            if (bug.IsMyItem())
            {
                bug.transform.position = position;
                bug.transform.rotation = rotation;
            }
            else
            {
                Notifications.SendNotification("[<color=red>Error</color>] You do not have ownership of the bug! Please manually grab it first.");
            }
        }

        public static void TeleportBat(Vector3 position, Quaternion rotation)
        {
            ThrowableBug bug = GameObject.Find("Cave Bat Holdable").GetComponent<ThrowableBug>();

            if (bug.IsMyItem())
            {
                bug.transform.position = position;
                bug.transform.rotation = rotation;
            }
            else
            {
                Notifications.SendNotification("[<color=red>Error</color>] You do not have ownership of the bat! Please manually grab it first.");
            }
        }

        public static void GrabBug()
        {
            if (ControllerInputPoller.instance.leftGrab) TeleportBug(GTPlayer.Instance.LeftHand.controllerTransform.position, Quaternion.identity);
            if (ControllerInputPoller.instance.rightGrab) TeleportBug(GTPlayer.Instance.RightHand.controllerTransform.position, Quaternion.identity);
        }

        public static void GrabBat()
        {
            if (ControllerInputPoller.instance.leftGrab) TeleportBat(GTPlayer.Instance.LeftHand.controllerTransform.position, Quaternion.identity);
            if (ControllerInputPoller.instance.rightGrab) TeleportBat(GTPlayer.Instance.RightHand.controllerTransform.position, Quaternion.identity);
        }

        public static void BugGun()
        {
            GunData data = Main.DeployGun(false);
            if (data.Triggering) TeleportBug(data.Position + Vector3.up, Quaternion.identity);
        }

        public static void BatGun()
        {
            GunData data = Main.DeployGun(false);
            if (data.Triggering) TeleportBat(data.Position + Vector3.up, Quaternion.identity);
        }

        public static void BecomeBug()
        {
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = Vector3.one * 9999f;
            TeleportBug(GTPlayer.Instance.headCollider.transform.position, GTPlayer.Instance.headCollider.transform.rotation);
        }

        public static void BecomeBat()
        {
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = Vector3.one * 9999f;
            TeleportBat(GTPlayer.Instance.headCollider.transform.position, GTPlayer.Instance.headCollider.transform.rotation);
        }

        public static float QuestDelay;
        public static void SetQuestScore(int score)
        {
            if (QuestDelay < Time.time)
            {
                QuestDelay = Time.time + 1.5f;
                VRRig.LocalRig.SetQuestScore(score);
            }
        }

        public static float CorruptDelay;
        public static void CorruptMode() // me and my friend found a gtag creepypasta thing so i decided to recreate it
        {
            if (Time.time > CorruptDelay)
            {
                CorruptDelay = Time.time + 10;
                foreach (Renderer rend in GameObject.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                {
                    if (rend.gameObject.activeInHierarchy)
                    {
                        if (Random.Range(0, 150) == 0)
                        {
                            rend.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                            rend.material.color = Color.magenta;
                        }
                        else
                        {
                            if (Random.Range(0, 5) == 0)
                            {
                                rend.material.mainTextureOffset = new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
                            }
                        }
                    }
                }
            }
        }

        public static float BlockDelay;
        public static void SpawnBlock(int piece, Vector3 position, Quaternion rotation)
        {
            BuilderTable.TryGetBuilderTableForZone(VRRig.LocalRig.zoneEntity.currentZone, out BuilderTable table);
            BuilderTableNetworking Networking = table.builderNetworking;

            if (NetworkSystem.Instance.IsMasterClient && BlockDelay < Time.time)
            {
                BlockDelay = Time.time + 0.15f;
                int id = table.CreatePieceId();

                object[] args = {
                    piece,
                    id,
                    BitPackUtils.PackWorldPosForNetwork(position),
                    BitPackUtils.PackQuaternionForNetwork(rotation),
                    0,
                    (byte)4,
                    1,
                    PhotonNetwork.LocalPlayer
                };

                Networking.photonView.RPC("PieceCreatedByShelfRPC", RpcTarget.All, args);
                Safety.FlushRPCs();
            }
        }

        public static Dictionary<string, AudioClip> TTSCache = new Dictionary<string, AudioClip>();
        public static IEnumerator NarrateText(string text, Action<AudioClip> callback)
        {
            if (TTSCache.TryGetValue(text, out AudioClip cachedClip))
            {
                callback?.Invoke(cachedClip);
                yield break;
            }

            string escapedText = System.Security.SecurityElement.Escape(text);
            string json = "[{\"voiceId\":\"Microsoft US English (David)\"," + "\"ssml\":\"<speak version=\\\"1.0\\\" xml:lang=\\\"en-US\\\">" + escapedText + "</speak>\"}]";
            string id;

            using (UnityWebRequest request = new UnityWebRequest("https://support.readaloud.app/ttstool/createParts", "POST"))
            {
                byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();
                string response = request.downloadHandler.text;

                id = response.Trim().TrimStart('[').TrimEnd(']').Trim('"');
            }

            using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip("https://support.readaloud.app/ttstool/getParts?q=" + UnityWebRequest.EscapeURL(id), AudioType.MPEG))
            {
                request.SetRequestHeader("Range", "bytes=0-");
                yield return request.SendWebRequest();
                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);

                callback?.Invoke(clip);
            }
        }

        public static bool WaitNarrateGun = false;
        public static void NarrateIDGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun)
                {
                    NarrateID(Data.Rig);
                }
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }
        public static void NarrateID(VRRig rig) => CoroutineRunner.Coroutine(NarrateText($"{rig.Creator.NickName}'s Player ID is {NetworkSystem.Instance.GetUserID(rig.Creator.ActorNumber)}", clip => Soundboard.PlayClip(clip)));

        public static void NarrateCreationDateGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun)
                {
                    NarrateCreationDate(Data.Rig);
                }
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }
        public static void NarrateCreationDate(VRRig rig) => CoroutineRunner.Coroutine(NarrateText($"{rig.Creator.NickName}'s account was created on {Main.GetCreationDate(rig)}", clip => Soundboard.PlayClip(clip)));

        public static void NarrateBirthdayGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun)
                {
                    NarrateBirthday(Data.Rig);
                }
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }
        public static void NarrateBirthday(VRRig rig)
        {
            string Date = Main.GetCreationDate(rig).Substring(0, Main.GetCreationDate(rig).Length - 6);
            if (Date.StartsWith("DEC 25") || Date.StartsWith("MAR 28") || Date.StartsWith("FEB 14") || Date.StartsWith("OCT 31") || Date.StartsWith("Load"))
            {
                Notifications.SendNotification("[<color=red>Error</color>] Unable to estimate player's birthday.");
            }
            else
            {
                CoroutineRunner.Coroutine(NarrateText($"{rig.Creator.NickName}, this is only 50% accurate, but is your birthday {Date}?", clip => Soundboard.PlayClip(clip)));
            }
        }

        public static void NarrateColorGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun) NarrateColor(Data.Rig);
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }
        public static void NarrateColor(VRRig rig) => CoroutineRunner.Coroutine(NarrateText($"{rig.Creator.NickName}'s color code is {Math.Round(rig.playerColor.r * 9)} {Math.Round(rig.playerColor.g * 9)} {Math.Round(rig.playerColor.b * 9)}", clip => Soundboard.PlayClip(clip)));

        public static void NarrateTurnGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun) NarrateTurn(Data.Rig);
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }
        public static void NarrateTurn(VRRig rig) => CoroutineRunner.Coroutine(NarrateText($"{rig.Creator.NickName}'s turn mode is {Main.GetTurnMode(rig)} at the speed {Main.GetTurnSpeed(rig)}", clip => Soundboard.PlayClip(clip)));

        public static void NarrateCosmeticsGun()
        {
            GunData Data = Main.DeployGun(true);

            if (Data.Triggering)
            {
                if (!WaitNarrateGun)
                {
                    NarrateCosmetics(Data.Rig);
                }
                WaitNarrateGun = true;
            }
            else
            {
                WaitNarrateGun = false;
            }
        }

        public static void NarrateCosmetics(VRRig rig)
        {
            string str = $"{rig.Creator.NickName} owns the following cosmetics: ";

            HashSet<string> cosmetics = PrivateManager.GetField<HashSet<string>>(rig, "_playerOwnedCosmetics");

            foreach (CosmeticsController.CosmeticItem itm in CosmeticsController.instance.allCosmetics)
            {
                if (cosmetics.Contains(itm.itemName)) str += CosmeticsController.instance.GetItemDisplayName(itm) + ", ";
            }

            CoroutineRunner.Coroutine(NarrateText(str, clip => Soundboard.PlayClip(clip)));
        }

        public static void MakeStupid()
        {
            foreach (VRRig rig in VRRigCache.ActiveRigs)
            {
                rig.GetComponent<GorillaMouthFlap>().EnableLeafBlower();
                PrivateManager.SetField(rig.GetComponent<GorillaEyeExpressions>(), "overrideUV", PrivateManager.GetField<Vector2>(rig.GetComponent<GorillaEyeExpressions>(), "ScreamUV"));
            }
        }
    }
}
