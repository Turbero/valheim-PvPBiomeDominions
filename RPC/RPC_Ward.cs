using PvPBiomeDominions.WardPlaceManagement;
using UnityEngine;

namespace PvPBiomeDominions.RPC
{
    public static class RPC_Ward
    {
        public static void RPC_RequestWardPlacement(long sender, long playerId, string characterName, Vector3 position)
        {
            Logger.Log("RPC_RequestWardPlacement called.");
            if (!ZNet.instance.IsServer())
                return;
            int maximum = WardUtils.GetMaxWards(position);
            if (maximum < 0)
            {
                WardPlacementResult(true, "");
                return;
            }
            int current = WardsDatabase.GetCount(characterName, position);

            bool allowed = current < maximum;
            string message = allowed
                ? ""
                : $"You have reached the maximum number of Wards ({maximum}) in this biome."; //TODO Translate
            WardPlacementResult(allowed, message);
        }

        private static void WardPlacementResult(bool allowed, string message) {
            Logger.Log("WardPlacementResult called.");
            Player player = Player.m_localPlayer;
            if (player == null)
                return;
            if (!allowed)
                MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, message);
        }

        public static void RPC_SaveWard(long sender, string characterName, string biomeName, string zdoid)
        {
            Logger.Log("[RPC_SaveWard] called.");
            if (WardsDatabase.Add(characterName, biomeName, zdoid))
            {
                Logger.Log($"Ward saved for player {characterName} in biome {biomeName} with ZDOID {zdoid}.");
            }
            else
            {
                Logger.Log($"Failed to save Ward for player {characterName} in biome {biomeName} with ZDOID {zdoid}. It may already exist.");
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