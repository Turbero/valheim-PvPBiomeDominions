using HarmonyLib;

namespace PvPBiomeDominions.PositionManagement.PlayersDatabase
{
    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
    public static class PlayerOnSpawnedPlayerDataDatabaseSyncPatch
    {
        private static void Postfix(Player __instance)
        {
            if (__instance != Player.m_localPlayer)
                return;

            PlayerDataDatabaseSync.RequestDatabase();
        }
    }
    
    public static class PlayerDataDatabaseSync
    {
        // Client requests initial database content
        public static void RequestDatabase()
        {
            if (ZNet.instance == null || ZNet.instance.IsServer())
                return;

            ZRoutedRpc.instance.InvokeRoutedRPC("RPC_RequestPlayerDataDatabase");
        }

        // Server receives request from client
        public static void RPC_RequestPlayerDataDatabase(long sender)
        {
            if (!ZNet.instance.IsServer())
                return;

            SendDatabase(sender);
        }

        // Server sends current content to everyone
        public static void BroadcastDatabase()
        {
            SendDatabase(ZRoutedRpc.Everybody);
        }

        private static void SendDatabase(long target)
        {
            ZPackage package = new ZPackage();
            package.Write(PlayerDataDatabase.Serialize());
            ZRoutedRpc.instance.InvokeRoutedRPC(target, "RPC_ReceivePlayerDataDatabase", package);
        }

        // Client receives and updates local data
        public static void RPC_ReceivePlayerDataDatabase(long sender, ZPackage package)
        {
            if (ZNet.instance == null || ZNet.instance.IsServer()) //Avoid sending to server itself
                return;

            string yaml = package.ReadString();

            PlayerDataDatabase.LoadFromString(yaml);
        }
    }
}