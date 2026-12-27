using System;
using HarmonyLib;
using PvPBiomeDominions.PositionManagement.UI;
using PvPBiomeDominions.PvPManagement;
using PvPBiomeDominions.WardPlaceManagement;

namespace PvPBiomeDominions.RPC
{
    [HarmonyPatch(typeof(Game), "Start")]
    public class GameStartPatch {
        private static void Prefix() {
            ZRoutedRpc.instance.Register("RPC_TombStoneAlertPlayer", new Action<long, bool>(RPC_TombstoneAlertPlayer.RPC_TombStoneAlertPlayer));
            ZRoutedRpc.instance.Register("RPC_RequestPlayerRelevantInfo", RPC_PlayersListPanel.RPC_RequestPlayerRelevantInfo);
            ZRoutedRpc.instance.Register("RPC_ResponsePlayerRelevantInfo", new Action<long, ZPackage>(RPC_PlayersListPanel.RPC_ResponsePlayerRelevantInfo));
            ZRoutedRpc.instance.Register("RPC_AddKillToKiller", new Action<long, string>(PvPKillCountPatch.RPC_AddKillToKiller));
            ZRoutedRpc.instance.Register("RPC_LogoutMessage", new Action<long, string>(RPC_Communication.PlayerLogoutRPC));
            
            ZRoutedRpc.instance.Register("RPC_RequestDatabase", WardDatabaseSync.RPC_RequestDatabase);
            ZRoutedRpc.instance.Register<ZPackage>("RPC_ReceiveDatabase", WardDatabaseSync.RPC_ReceiveDatabase);
            ZRoutedRpc.instance.Register("RPC_SaveWard", new Action<long, string, string>(RPC_Ward.RPC_SaveWard));
            ZRoutedRpc.instance.Register("RPC_RemoveWard", new Action<long, long, string>(RPC_Ward.RPC_RemoveWard));
            ZRoutedRpc.instance.Register("RPC_SetWards", new Action<long, string, string, int>(RPC_Ward.RPC_SetWards));
            ZRoutedRpc.instance.Register("RPC_ResetWards", new Action<long, string, string>(RPC_Ward.RPC_ResetWards));

            if (ZNet.instance == null)
                return;
            if (ZNet.instance.IsServer())
                WardsDatabase.Load();
        }
    }
}