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
            int maxWards = 0;
            switch (biome)
            {
                case Heightmap.Biome.Meadows: maxWards = ConfigurationFile.maxWardsInMeadows.Value; break;
                case Heightmap.Biome.BlackForest: maxWards = ConfigurationFile.maxWardsInBlackForest.Value; break;
                case Heightmap.Biome.Swamp: maxWards = ConfigurationFile.maxWardsInSwamp.Value; break;
                case Heightmap.Biome.Mountain: maxWards = ConfigurationFile.maxWardsInMountain.Value; break;
                case Heightmap.Biome.Plains: maxWards = ConfigurationFile.maxWardsInPlains.Value; break;
                case Heightmap.Biome.Mistlands: maxWards = ConfigurationFile.maxWardsInMistlands.Value; break;
                case Heightmap.Biome.AshLands: maxWards = ConfigurationFile.maxWardsInAshlands.Value; break;
                case Heightmap.Biome.DeepNorth: maxWards = ConfigurationFile.maxWardsInDeepNorth.Value; break;
                case Heightmap.Biome.Ocean: maxWards = ConfigurationFile.maxWardsInOcean.Value; break;
            }
            
            return maxWards < 0 ? int.MaxValue : maxWards;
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

        public static string GetPlatformIdLocalPlayer()
        {
            if (Player.m_localPlayer == null)
                return "";
            
            ZDOID zdoid = Player.m_localPlayer.GetZDOID();
            foreach (ZNet.PlayerInfo pi in ZNet.instance.GetPlayerList())
            {
                ZDOID playerZdoid = pi.m_characterID;
                if (zdoid.Equals(playerZdoid))
                    return pi.m_userInfo.m_id.ToString();
            }

            return "";
        }
    }
}