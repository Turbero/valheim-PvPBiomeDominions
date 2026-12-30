using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using PvPBiomeDominions.FilesManagement;
using PvPBiomeDominions.Helpers;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PvPBiomeDominions.WardPlaceManagement
{
    public static class WardsDatabase
    {
        private static readonly string FilePath = Path.Combine(Paths.ConfigPath, ModPaths.WardsFile);

        private static Dictionary<string, List<WardBiomeEntry>> _data = new Dictionary<string, List<WardBiomeEntry>>(StringComparer.OrdinalIgnoreCase);

        private static readonly object _lock = new object();

        private static readonly ISerializer _serializer = new SerializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();

        private static readonly IDeserializer _deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties()
                .Build();

        public static void Load()
        {
            Logger.Log("Loading wards database.");
            lock (_lock)
            {
                
                WardDatabaseFileWatcher.Initialize(FilePath);
                if (!File.Exists(FilePath))
                {
                    _data = new Dictionary<string, List<WardBiomeEntry>>(StringComparer.OrdinalIgnoreCase);

                    SaveInternal();
                    return;
                }

                try
                {
                    string yaml = File.ReadAllText(FilePath);

                    var loaded = _deserializer.Deserialize<Dictionary<string, List<WardBiomeEntry>>>(yaml);

                    _data = loaded != null
                        ? new Dictionary<string, List<WardBiomeEntry>>(loaded, StringComparer.OrdinalIgnoreCase)
                        : new Dictionary<string, List<WardBiomeEntry>>(StringComparer.OrdinalIgnoreCase);

                }
                catch (Exception ex)
                {
                    Logger.LogError($"Error loading Wards database: {ex}");
                    _data = new Dictionary<string, List<WardBiomeEntry>>(StringComparer.OrdinalIgnoreCase);
                }
            }
            
            WardDatabaseSync.BroadcastDatabase();
        }
        
        public static string GetWardsYamlKeyLocalPlayer(long creatorId)
        {
            return Player.m_localPlayer.GetPlayerName() + " - " + creatorId + " - " + GameManager.GetPlatformIdLocalPlayer();
        }

        public static int GetCount(string yamlKey, Vector3 biomePosition)
        {
            string biome = WardUtils.GetBiomeName(biomePosition);
            
            lock (_lock)
            {
                WardBiomeEntry entry = GetEntry(yamlKey, biome);
                return entry?.count ?? 0;
            }
        }

        public static bool Add(string yamlKey, string biome)
        {
            Logger.Log("Adding ward to database...");
            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(yamlKey) ||
                    string.IsNullOrWhiteSpace(biome))
                    return false;

                if (!_data.TryGetValue(yamlKey, out var entries))
                {
                    entries = new List<WardBiomeEntry>();
                    _data[yamlKey] = entries;
                }

                WardBiomeEntry entry = GetEntry(yamlKey, biome);
                if (entry == null)
                {
                    entry = new WardBiomeEntry
                    {
                        biome = biome,
                        count = 0,
                    };
                    entries.Add(entry);
                }
                entry.count++;
                
                SaveInternal();
                return true;
            }
        }

        public static bool Remove(string yamlKey, string biomeName)
        {
            Logger.Log("Removing ward from database...");
            lock (_lock)
            {
                if (!_data.TryGetValue(yamlKey, out var entries))
                    return false;

                WardBiomeEntry entry = entries.FirstOrDefault(e => e.biome.Equals(biomeName, StringComparison.OrdinalIgnoreCase));
                if (entry == null)
                    return false;

                entry.count--;
                if (entry.count == 0)
                    entries.Remove(entry);
                if (entries.Count == 0)
                    _data.Remove(yamlKey);

                SaveInternal();
                return true;
            }
        }

        public static bool RemoveByCreatorId(long creatorId, string biomeName)
        {
            Logger.Log($"RemoveByCreatorId {creatorId} and {biomeName}from database...");
            lock (_lock)
            {
                foreach (var yamlKey in _data.Keys.ToList())
                {
                    if (yamlKey.Contains(" - " + creatorId + " - "))
                        if (Remove(yamlKey, biomeName))
                            return true;
                }

                return false;
            }
        }

        private static WardBiomeEntry GetEntry(string yamlKey, string biome) {
            if (string.IsNullOrWhiteSpace(yamlKey))
                return null;

            if (!_data.TryGetValue(yamlKey, out var entries))
                return null;

            return entries.FirstOrDefault(e => string.Equals(e.biome, biome, StringComparison.OrdinalIgnoreCase));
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
                    WardDatabaseSync.BroadcastDatabase();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error saving Wards database: {ex}");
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
            var loaded = _deserializer.Deserialize<Dictionary<string, List<WardBiomeEntry>>>(yaml);
            lock (_lock)
            {
                _data = loaded ?? new Dictionary<string, List<WardBiomeEntry>>();
            }
        }

        public static bool SetWards(string platformId, string biomeName, int newAmount)
        {
            Logger.Log($"SetWards called for platformId {platformId} and biome {biomeName}.");
            lock (_lock)
            {
                bool found = false;
                foreach (var yamlKey in _data.Keys.ToList())
                {
                    if (yamlKey.Contains(platformId))
                    {
                        WardBiomeEntry entry = GetEntry(yamlKey, biomeName);
                        if (entry != null)
                        {
                            entry.count = newAmount;
                            found = true;
                        }
                    }
                }

                if (found)
                {
                    SaveInternal();
                    return true;
                }
                else
                {
                    Logger.Log($"No entries found for platformId {platformId} and biome {biomeName}.");
                    return false;
                }
            }
        }

        public static bool ResetWards(string platformId, string biomeName)
        {
            Logger.Log($"ResetWards called for platformId {platformId} and biome {biomeName}.");
            lock (_lock)
            {
                bool found = false;
                foreach (var yamlKey in _data.Keys.ToList())
                {
                    if (!found && yamlKey.Contains(platformId))
                    {
                        if (biomeName != null)
                        {
                            WardBiomeEntry entry = GetEntry(yamlKey, biomeName);
                            if (entry != null)
                            {
                                entry.count = 0;
                                found = true;
                            }
                        }
                        else
                        {
                            _data.Remove(yamlKey);
                        }
                    }
                }

                SaveInternal();
                return true;
                
            }
        }
    }
}
