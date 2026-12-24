using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using UnityEngine;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PvPBiomeDominions.WardPlaceManagement
{
    public static class WardsDatabase
    {
        private static readonly string FilePath = Path.Combine(Paths.ConfigPath, "PvPBiomeDominions_guardian_stones.yaml");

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

                    foreach (var entries in _data.Values)
                    {
                        if (entries == null)
                            continue;

                        foreach (var entry in entries)
                        {
                            if (entry.zdoids == null)
                                entry.zdoids = new List<string>();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Error loading Wards database: {ex}");

                    _data = new Dictionary<string, List<WardBiomeEntry>>(StringComparer.OrdinalIgnoreCase);
                }
            }
            
            WardDatabaseSync.BroadcastDatabase();
        }

        public static int GetCount(string characterName, Vector3 biomePosition)
        {
            string biome = WardUtils.GetBiomeName(biomePosition);
            
            lock (_lock)
            {
                WardBiomeEntry entry = GetEntry(characterName, biome);

                return entry?.zdoids.Count ?? 0;
            }
        }

        public static bool Contains(string characterName, string zdoid)
        {
            lock (_lock)
            {
                if (!_data.TryGetValue(characterName, out var entries))
                    return false;

                return entries.Any(entry => entry.zdoids.Contains(zdoid));
            }
        }

        public static bool Add(string characterName, string biome, string zdoid)
        {
            Logger.Log("Adding ward to database...");
            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(characterName) ||
                    string.IsNullOrWhiteSpace(biome) ||
                    string.IsNullOrWhiteSpace(zdoid))
                    return false;

                if (Contains(characterName, zdoid))
                    return false;

                if (!_data.TryGetValue(characterName, out var entries))
                {
                    entries = new List<WardBiomeEntry>();
                    _data[characterName] = entries;
                }

                WardBiomeEntry entry = GetEntry(characterName, biome);

                if (entry == null)
                {
                    entry = new WardBiomeEntry
                    {
                        biome = biome,
                        zdoids = new List<string>()
                    };

                    entries.Add(entry);
                }

                entry.zdoids.Add(zdoid);

                SaveInternal();

                return true;
            }
        }

        public static bool Remove(string characterName, string zdoid)
        {
            Logger.Log("Removing ward from database...");
            lock (_lock)
            {
                if (!_data.TryGetValue(characterName, out var entries))
                    return false;

                WardBiomeEntry entry = entries.FirstOrDefault(e => e.zdoids.Contains(zdoid));

                if (entry == null)
                    return false;

                entry.zdoids.Remove(zdoid);

                if (entry.zdoids.Count == 0)
                    entries.Remove(entry);

                if (entries.Count == 0)
                    _data.Remove(characterName);

                SaveInternal();

                return true;
            }
        }

        public static bool RemoveByZDOID(string zdoid)
        {
            Logger.Log("RemovingByZDOID from database...");
            lock (_lock)
            {
                foreach (var character in _data.Keys.ToList())
                {
                    if (Remove(character, zdoid))
                        return true;
                }

                return false;
            }
        }

        private static WardBiomeEntry GetEntry(string characterName, string biome) {
            if (string.IsNullOrWhiteSpace(characterName))
                return null;

            if (!_data.TryGetValue(characterName, out var entries))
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
        
        /*private static readonly ISerializer _serializer =
            new SerializerBuilder().Build();

        private static readonly IDeserializer _deserializer =
            new DeserializerBuilder().Build();*/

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
    }
}
