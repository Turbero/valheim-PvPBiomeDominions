using HarmonyLib;

namespace PvPBiomeDominions.WardPlaceManagement
{
    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
    public static class Player_OnSpawned_WardDatabaseSync_Patch
    {
        private static void Postfix(Player __instance)
        {
            if (__instance != Player.m_localPlayer)
                return;

            WardDatabaseSync.RequestDatabase();
        }
    }
    
    public static class WardDatabaseSync
    {
        // Client requests initial database content
        public static void RequestDatabase()
        {
            if (ZNet.instance == null || ZNet.instance.IsServer())
                return;

            ZRoutedRpc.instance.InvokeRoutedRPC("RPC_RequestDatabase");
        }

        // Server receives request from client
        public static void RPC_RequestDatabase(long sender)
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
            package.Write(WardsDatabase.Serialize());

            ZRoutedRpc.instance.InvokeRoutedRPC(target, "RPC_ReceiveDatabase", package);
        }

        // Client receives and updates local data
        public static void RPC_ReceiveDatabase(long sender, ZPackage package)
        {
            if (ZNet.instance == null || ZNet.instance.IsServer()) //Avoid sending to server itself
                return;

            string yaml = package.ReadString();

            WardsDatabase.LoadFromString(yaml);
        }
    }
}