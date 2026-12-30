using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using PvPBiomeDominions.FilesManagement;
using PvPBiomeDominions.Helpers;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PvPBiomeDominions.PositionManagement.PlayersDatabase
{
    public static class PlayerDataDatabase
    {
        private static readonly string FilePath = Path.Combine(Paths.ConfigPath, ModPaths.PlayerInfoFile);

        private static Dictionary<string, PlayerDataEntry> _data = new Dictionary<string, PlayerDataEntry>(StringComparer.OrdinalIgnoreCase);

        private static readonly object _lock = new object();

        private static readonly ISerializer _serializer = new SerializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();

        private static readonly IDeserializer _deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();

        public static void Load()
        {
            Logger.Log("Loading PlayerInfos database.");
            lock (_lock)
            {
                
                PlayerDataFileWatcher.Initialize(FilePath);
                if (!File.Exists(FilePath))
                {
                    _data = new Dictionary<string, PlayerDataEntry>(StringComparer.OrdinalIgnoreCase);

                    SaveInternal();
                    return;
                }

                try
                {
                    string yaml = File.ReadAllText(FilePath);

                    var loaded = _deserializer.Deserialize<Dictionary<string, PlayerDataEntry>>(yaml);

                    _data = loaded != null
                        ? new Dictionary<string, PlayerDataEntry>(loaded, StringComparer.OrdinalIgnoreCase)
                        : new Dictionary<string, PlayerDataEntry>(StringComparer.OrdinalIgnoreCase);

                }
                catch (Exception ex)
                {
                    Logger.LogError($"Error loading PlayerData database: {ex}");
                    _data = new Dictionary<string, PlayerDataEntry>(StringComparer.OrdinalIgnoreCase);
                }
            }
            
            PlayerDataDatabaseSync.BroadcastDatabase();
        }
        
        public static string GetPlayerDataYamlKeyLocalPlayer()
        {
            return Player.m_localPlayer.GetPlayerName() + " - " + GameManager.GetPlatformIdLocalPlayer();
        }

        public static bool Add(string yamlKey, PlayerDataEntry playerDataEntry)
        {
            Logger.Log("Adding PlayerData to database...");
            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(yamlKey) || playerDataEntry == null)
                    return false;

                _data[yamlKey] = playerDataEntry;
                
                SaveInternal();
                return true;
            }
        }

        public static bool Remove(string yamlKey)
        {
            Logger.Log("Removing PlayerData from database...");
            lock (_lock)
            {
                if (!_data.Remove(yamlKey))
                    return false;

                SaveInternal();
                return true;
            }
        }

        private static void SaveInternal()
        {
            Logger.Log("SaveInternal...");
            try
            {
                string yaml = _serializer.Serialize(_data);

                // Guardado normal, sin escritura atómica.
                File.WriteAllText(FilePath, yaml);
                
                if (ZNet.instance != null && ZNet.instance.IsServer())
                {
                    PlayerDataDatabaseSync.BroadcastDatabase();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error saving PlayerInfos database: {ex}");
            }
        }

        public static string Serialize()
        {
            lock (_lock)
            {
                return _serializer.Serialize(_data);
            }
        }

        public static void LoadFromString(string yaml)
        {
            var loaded = _deserializer.Deserialize<Dictionary<string, PlayerDataEntry>>(yaml);
            lock (_lock)
            {
                _data = loaded ?? new Dictionary<string, PlayerDataEntry>(StringComparer.OrdinalIgnoreCase);
            }
        }
    }
}
