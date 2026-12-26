using HarmonyLib;
using PvPBiomeDominions.Helpers;
using UnityEngine;

namespace PvPBiomeDominions.WardPlaceManagement
{
    [HarmonyPatch(typeof(Player), nameof(Player.PlacePiece))]
    public class WardPlacementPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(Player __instance, Piece piece, Vector3 pos, Quaternion rot, bool doAttack, bool cheated)
        {
            Logger.Log("Player.PlacePiece called");
            if (!WardUtils.IsWard(piece))
                return true;

            if (__instance != Player.m_localPlayer)
                return true;

            string yamlKey = WardsDatabase.GetWardsYamlKeyLocalPlayer();
            int currentWards = WardsDatabase.GetCount(yamlKey, pos);
            int maxWards = WardUtils.GetMaxWardsAllowedInBiome(pos);
            Logger.Log($"Current Wards: {currentWards}, Max Wards: {maxWards}");
            if (currentWards >= maxWards)
            {
                MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, ConfigurationFile.maxWardsReachedText.Value.Replace("{0}", maxWards.ToString()));
                return false;
            }

            return true;
        }
    }
    
    [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.OnPlaced))]
    public class WardOnPlacedPatch
    {
        [HarmonyPostfix]
        public static void Postfix(WearNTear __instance)
        {
            Logger.Log("WearNTear.OnPlaced called");
            if (__instance == null)
                return;
            
            Piece piece = (Piece)GameManager.GetPrivateValue(__instance, "m_piece");
            if (piece == null)
                return;
            
            if (!WardUtils.IsWard(piece))
                return;
            
            ZNetView nview = __instance.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid())
                return;
            
            ZDO zdo = nview.GetZDO();
            
            if (zdo == null)
                return;
            
            string biomeName = WardUtils.GetBiomeName(__instance.transform.position);
            string zdoid = WardUtils.GetZDOID(zdo);
            long creator = piece.GetCreator();
            if (creator != Player.m_localPlayer.GetPlayerID())
            {
                Logger.Log("Creator does not match local player. Skipping RPC call.");
                return;
            }
            
            //Save in server database
            string yamlKey = WardsDatabase.GetWardsYamlKeyLocalPlayer();
            ZRoutedRpc.instance.InvokeRoutedRPC(0L, "RPC_SaveWard", yamlKey, biomeName, zdoid);
            Logger.Log("WearNTear.OnPlaced ended.");
        }
    }

    [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.Destroy))]
    public class WardDestroyPatch
    {
        public static void Prefix(WearNTear __instance, out ZDO __state)
        {
            //Save zdo before destruction
            __state = null;
            ZNetView nview = __instance.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid())
                return;
            __state = nview.GetZDO();
        }
        
        public static void Postfix(WearNTear __instance, ZDO __state)
        {
            Logger.Log("WearNTear.Destroy called...");
            Piece piece = (Piece)GameManager.GetPrivateValue(__instance, "m_piece");
            if (piece == null)
                return;
            if (!WardUtils.IsWard(piece))
                return;
            
            string zdoid = WardUtils.GetZDOID(__state);
            
            // Delete in server database
            ZRoutedRpc.instance.InvokeRoutedRPC(0L, "RPC_RemoveWard", zdoid);
            Logger.Log("WearNTear.Destroy ended");
        }
    }
}