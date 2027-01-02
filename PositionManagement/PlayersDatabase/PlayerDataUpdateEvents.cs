using PvPBiomeDominions.RPC;

namespace PvPBiomeDominions.PositionManagement.PlayersDatabase
{
    public static class PlayerDataUpdateEvents
    {
        public static void RegisterPlayerDataUpdateEvents()
        {
            Guilds.API.RegisterOnGuildCreated(guild =>
            {
                Logger.Log($"[UpdateGuildNameOnLocalPlayer();] Guild created: {guild.Name}");
                UpdateGuildNameOnLocalPlayerInServer();
            });

            Guilds.API.RegisterOnGuildDeleted(guild =>
            {
                Logger.Log($"[RegisterOnGuildDeleted] Guild deleted: {guild.Name}");
                UpdateGuildNameOnLocalPlayerInServer();
                
                //TODO Delete guild from other offline players
                
            });
            
            Guilds.API.RegisterOnGuildJoined((guild, playerReference) =>
            {
                Logger.Log($"[RegisterOnGuildJoined] Guild joined: {guild.Name}");
                UpdateGuildNameOnLocalPlayerInServer();
            });
        }

        private static void UpdateGuildNameOnLocalPlayerInServer()
        {
            RPC_PlayerData.RPC_SavePlayerDataClient(Player.m_localPlayer.GetZDOID().UserID);
        }
    }
}