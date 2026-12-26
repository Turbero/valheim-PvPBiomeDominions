using PvPBiomeDominions.WardPlaceManagement;
using UnityEngine;

namespace PvPBiomeDominions.RPC
{
    public static class RPC_Ward
    {
        public static void RPC_SaveWard(long sender, string yamlKey, string biomeName, string zdoid)
        {
            Logger.Log("[RPC_SaveWard] called.");
            if (WardsDatabase.Add(yamlKey, biomeName, zdoid))
            {
                Logger.Log($"Ward saved for player {yamlKey} in biome {biomeName} with ZDOID {zdoid}.");
            }
            else
            {
                Logger.Log($"Failed to save Ward for player {yamlKey} in biome {biomeName} with ZDOID {zdoid}. It may already exist.");
            }
        }

        public static void RPC_RemoveWard(long sender, string zdoid)
        {
            Logger.Log("[RPC_RemoveWard] called.");
            if (WardsDatabase.RemoveByZDOID(zdoid))
            {
                Logger.Log($"Ward with ZDOID {zdoid} removed from database.");
            }
            else
            {
                Logger.Log($"Failed to remove Ward with ZDOID {zdoid}. It may not exist in the database.");
            }
        }
    }
}