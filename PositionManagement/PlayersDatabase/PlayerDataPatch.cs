using HarmonyLib;
using JetBrains.Annotations;

namespace PvPBiomeDominions.PositionManagement.PlayersDatabase
{
    
    [HarmonyPatch(typeof(ZNet), nameof(ZNet.Save))]
    public static class SavePlayerDataPatch
    {
        [UsedImplicitly]
        public static void Prefix(bool sync, bool saveOtherPlayerProfiles, bool waitForNextFrame, ref ZNet __instance)
        {
            if (!__instance.IsServer()) return;
            ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, "RPC_SavePlayerDataClient", true);
        }
    }
}