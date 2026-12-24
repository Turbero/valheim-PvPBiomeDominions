using System.Linq;
using TMPro;
using UnityEngine;

namespace PvPBiomeDominions.WardPlaceManagement
{
    public static class WardUtils
    {

        public static int GetMaxWards(Vector3 biomePosition)
        {
            //Custom biome
            if (!string.IsNullOrEmpty(ConfigurationFile.wardCreationForbiddenInCustomBiomes.Value) && Minimap.instance != null)
            {
                string currentCustomBiomeName = Minimap.instance.transform.Find("small/small_biome")?.GetComponent<TextMeshProUGUI>()?.text;
                if (currentCustomBiomeName != null) {
                    foreach (var customBiomeName in ConfigurationFile.maxWardsInCustomBiomes.Value.Split(',').ToList())
                    {
                        string[] parts = customBiomeName.Split(':');
                        if (parts[0].Equals(currentCustomBiomeName))
                            return int.Parse(parts[1]);
                    }
                }
            }

            //Vanilla biomes
            Heightmap.Biome biome = GetBiome(biomePosition);
            switch (biome)
            {
                case Heightmap.Biome.Meadows: return ConfigurationFile.maxWardsInMeadows.Value;
                case Heightmap.Biome.BlackForest: return ConfigurationFile.maxWardsInBlackForest.Value;
                case Heightmap.Biome.Swamp: return ConfigurationFile.maxWardsInSwamp.Value;
                case Heightmap.Biome.Mountain: return ConfigurationFile.maxWardsInMountain.Value;
                case Heightmap.Biome.Plains: return ConfigurationFile.maxWardsInPlains.Value;
                case Heightmap.Biome.Mistlands: return ConfigurationFile.maxWardsInMistlands.Value;
                case Heightmap.Biome.AshLands: return ConfigurationFile.maxWardsInAshlands.Value;
                case Heightmap.Biome.DeepNorth: return ConfigurationFile.maxWardsInDeepNorth.Value;
                case Heightmap.Biome.Ocean: return ConfigurationFile.maxWardsInOcean.Value;
                default: return -1;
            }
        }

        public static bool IsWard(Piece piece)
        {
            if (piece == null)
                return false;

            string name = piece.name.Replace("(Clone)", "");
            return name.ToLowerInvariant().Contains("guard_stone") || ConfigurationFile.wardModsPrefabIds.Value.ToLowerInvariant().Contains(name.ToLowerInvariant());
        }

        public static string GetZDOID(ZDO zdo)
        {
            if (zdo == null)
                return null;

            return zdo.m_uid.UserID + ":" + zdo.m_uid.ID;
        }

        public static string GetCharacterName(long playerId)
        {
            if (ZNet.instance == null)
                return null;

            foreach (ZNet.PlayerInfo player in ZNet.instance.GetPlayerList())
            {
                if (player.m_characterID.ID == playerId)
                    return player.m_name;
            }

            return null;
        }

        public static Heightmap.Biome GetBiome(Vector3 position)
        {
            return WorldGenerator.instance.GetBiome(position);
        }
        
        public static string GetBiomeName(Vector3 biomePosition)
        {
            //Custom biome
            if (!string.IsNullOrEmpty(ConfigurationFile.wardCreationForbiddenInCustomBiomes.Value) && Minimap.instance != null)
            {
                string currentCustomBiomeName = Minimap.instance.transform.Find("small/small_biome")?.GetComponent<TextMeshProUGUI>()?.text;
                if (currentCustomBiomeName != null)
                {
                    return currentCustomBiomeName;
                }
            }

            //Vanilla biomes
            return WorldGenerator.instance.GetBiome(biomePosition).ToString();
        }
    }
}