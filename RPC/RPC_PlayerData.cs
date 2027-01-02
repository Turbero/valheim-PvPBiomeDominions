using System;
using Guilds;
using PvPBiomeDominions.Helpers;
using PvPBiomeDominions.PositionManagement.PlayersDatabase;

namespace PvPBiomeDominions.RPC
{
    public static class RPC_PlayerData
    {
        public static void RPC_SavePlayerDataClient(long sender, bool notRpc = false)
        {
            if (!notRpc) {
                Logger.Log("[RPC_SavePlayerDataClient] called. sender = " + sender);
                if (sender == 0L) return;
            } else{
                Logger.Log("[RPC_SavePlayerDataClient] called directly (not via RPC).");
            }

            string yamlKey = PlayerDataDatabase.GetPlayerDataYamlKeyLocalPlayer();
            Logger.Log("yamlKey = " + yamlKey);
            if (" - ".Equals(yamlKey)) return;
            
            ZPackage pkg = new ZPackage();
            pkg.Write(yamlKey);
            pkg.Write(EpicMMOSystem_API.GetLevel());
            
            pkg.Write(API.GetOwnGuild() == null ? "" : API.GetOwnGuild().Name);
            pkg.Write(API.GetOwnGuild() == null ? -1 : API.GetOwnGuild().General.icon);
            pkg.Write(DateTime.UtcNow.ToString("o"));
            ZRoutedRpc.instance.InvokeRoutedRPC("RPC_SavePlayerDataServer", pkg);
        }
        
        public static void RPC_SavePlayerDataServer(long sender, ZPackage package)
        {
            Logger.Log("[RPC_SavePlayerDataServer] called. sender = " + sender);

            string yamlKey = package.ReadString();
            string playerName = GameManager.GetPlayerNameFromYamlKey(yamlKey);
            PlayerDataEntry playerDataEntry = new PlayerDataEntry
            {
                playerName = playerName,
                level = package.ReadInt(),
                guildName = package.ReadString(),
                guildIconId = package.ReadInt(),
                lastSeen = package.ReadString()
            };
            if (PlayerDataDatabase.Add(yamlKey, playerDataEntry))
            {
                Logger.Log($"PlayerData saved for player {yamlKey}.");
            }
            else
            {
                Logger.Log($"Failed to save PlayerData for player {yamlKey}. It may already exist.");
            }
        }
    }
}