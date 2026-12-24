using HarmonyLib;
using PvPBiomeDominions.RulesManagement;
using PvPBiomeDominions.WardPlaceManagement;

namespace PvPBiomeDominions.PvPManagement
{
    [HarmonyPatch(typeof(Player), "TryPlacePiece")]
    public static class PvPWardPatch
    {
        static bool Prefix(Player __instance, Piece piece)
        {
            if (WardUtils.IsWard(piece))
            {
                Logger.Log("Ward creation detected. Checking...");
                if (!WardRuleManagement.IsWardCreationAllowedInCurrentBiomeRule())
                {
                    Logger.Log("Not allowed in current biome.");
                    __instance.Message(MessageHud.MessageType.Center, ConfigurationFile.wardCreationNotAllowed.Value);
                    return false;
                }
            }
            Logger.Log("Allowed!");
            return true;
        }
    }
}