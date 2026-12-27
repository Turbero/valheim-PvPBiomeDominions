using PvPBiomeDominions.Helpers;

namespace PvPBiomeDominions.WardPlaceManagement
{
    public class WardCommands
    {
        public static void RegisterConsoleCommand()
        {
            new Terminal.ConsoleCommand("pvpbd_set_wards", "[player] [biome]", args =>
            {
                if (Player.m_localPlayer == null) return;
                if (!GameManager.IsAdmin(Player.m_localPlayer.GetPlayerName()))
                {
                    args.Context.AddString("You are not an admin.");
                    return;
                }
                
                if (args.Args.Length < 3)
                {
                    args.Context.AddString("Usage: pvpbd_set_wards <player> <biome>");
                    return;
                }
                
                ZRoutedRpc.instance.InvokeRoutedRPC(0L, "RPC_SetWards", args.Args[1], args.Args[2]);
            });
            new Terminal.ConsoleCommand("pvpbd_reset_wards", "[player] [biome]", args =>
            {
                if (Player.m_localPlayer == null) return;
                if (!GameManager.IsAdmin(Player.m_localPlayer.GetPlayerName()))
                {
                    args.Context.AddString("You are not an admin.");
                    return;
                }
                
                if (args.Args.Length < 2)
                {
                    args.Context.AddString("Usage: pvpbd_reset_wards <platformId> or pvpbd_reset_wards <playerName> <biomeName>");
                    return;
                }
                
                ZRoutedRpc.instance.InvokeRoutedRPC(0L, "RPC_ResetWards", args.Args[1], args.Args.Length >= 3 ? args.Args[2] : null);
            }, onlyAdmin: true);

        }
    }
}