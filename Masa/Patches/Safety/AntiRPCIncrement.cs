using HarmonyLib;
using Photon.Pun;

namespace Masa.Patches.Safety
{
    class AntiRPCIncrement
    {
        // this is useless now and it actualy helps to not patch this because it is already managed in the other ac patch

        //[HarmonyPatch(typeof(VRRig), "IncrementRPC", typeof(PhotonMessageInfoWrapped), typeof(string))]
        //public class DontDoIt
        //{
        //    private static bool Prefix(PhotonMessageInfoWrapped info, string sourceCall)
        //    {
        //        return false;
        //    }
        //}

        //[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCall", typeof(PhotonMessageInfo), typeof(string))]
        //public class AntiCall
        //{
        //    private static bool Prefix(PhotonMessageInfo info, string callingMethod = "")
        //    {
        //        return false;
        //    }
        //}

        //[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCallLocal")]
        //public class NoLocalCall
        //{
        //    private static bool Prefix(PhotonMessageInfoWrapped infoWrapped, string rpcFunction)
        //    {
        //        return false;
        //    }
        //}
    }
}
