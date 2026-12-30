using System.IO;
using BepInEx;

namespace PvPBiomeDominions.FilesManagement
{
    public static class ModPaths
    {
        public static string DirectoryPath => Path.Combine(Paths.ConfigPath, "PvPBiomeDominions");

        public static string WardsFile => Path.Combine(DirectoryPath, "wards.yaml");
        public static string PlayerInfoFile => Path.Combine(DirectoryPath, "player_info.yaml");

        public static void Initialize()
        {
            Directory.CreateDirectory(DirectoryPath);
        }
    }
}