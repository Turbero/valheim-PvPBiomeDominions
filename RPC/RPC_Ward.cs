using PvPBiomeDominions.WardPlaceManagement;

namespace PvPBiomeDominions.RPC
{
    public static class RPC_Ward
    {
        public static void RPC_SaveWard(long sender, string yamlKey, string biomeName)
        {
            Logger.Log("[RPC_SaveWard] called.");
            if (WardsDatabase.Add(yamlKey, biomeName))
            {
                Logger.Log($"Ward saved for player {yamlKey} in biome {biomeName}.");
            }
            else
            {
                Logger.Log($"Failed to save Ward for player {yamlKey} in biome {biomeName}. It may already exist.");
            }
        }

        public static void RPC_RemoveWard(long sender, long creatorId, string biomeName)
        {
            Logger.Log("[RPC_RemoveWard] called.");
            if (WardsDatabase.RemoveByCreatorId(creatorId, biomeName))
            {
                Logger.Log($"Ward with creatorId {creatorId} removed from database.");
            }
            else
            {
                Logger.Log($"Failed to remove Ward with creatorId {creatorId}. It may not exist in the database.");
            }
        }

        public static void RPC_SetWards(long sender, string platformId, string biomeName, string newAmount)
        {
            Logger.Log("[RPC_SetWards] called.");
            if (int.TryParse(newAmount, out int parsedAmount) && WardsDatabase.SetWards(platformId, biomeName, parsedAmount))
            {
                Logger.Log($"Wards set for platformId {platformId} in biome {biomeName} to {newAmount}.");
            }
            else
            {
                Logger.Log($"Failed to set Wards for platformId {platformId} in biome {biomeName}.");
            }
        }
        
        public static void RPC_ResetWards(long sender, string platformId, string biomeName) {
            Logger.Log("[RPC_ResetWards] called.");
            if (WardsDatabase.ResetWards(platformId, biomeName))
            {
                Logger.Log($"Wards reset for platformId {platformId} in biome {biomeName}.");
            }
            else
            {
                Logger.Log($"Failed to reset Wards for platformId {platformId} in biome {biomeName}.");
            }
        }
    }
}