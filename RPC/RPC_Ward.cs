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
    }
}