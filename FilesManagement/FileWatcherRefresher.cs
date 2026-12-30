using System;
using HarmonyLib;
using PvPBiomeDominions.WardPlaceManagement;

namespace PvPBiomeDominions.FilesManagement
{
    [HarmonyPatch(typeof(ZNet), "Update")]
    public static class WardDatabaseZNetUpdatePatch
    {
        public static void Postfix()
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return;

            if (!WardDatabaseFileWatcher.ConsumeChanges())
                return;

            try
            {
                WardsDatabase.Load();
            }
            catch (Exception ex)
            {
                Logger.Log($"Error reloading ward database: {ex}");
                WardDatabaseFileWatcher.Retry();
            }
        }
    }

    [HarmonyPatch(typeof(ZNet), "OnDestroy")]
    public static class WardDatabaseZNetOnDestroyPatch
    {
        public static void Postfix()
        {
            WardDatabaseFileWatcher.Dispose();
        }
    }
}