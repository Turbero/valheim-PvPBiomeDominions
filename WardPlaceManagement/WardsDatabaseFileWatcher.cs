using System;
using System.IO;
using System.Diagnostics;
using HarmonyLib;

namespace PvPBiomeDominions.WardPlaceManagement
{
    [HarmonyPatch(typeof(ZNet), "Update")]
    public static class WardDatabaseZNetUpdatePatch
    {
        public static void Postfix()
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer())
                return;

            if (!WardDatabaseFileWatcher.ConsumeChanges())
                return;

            try
            {
                WardsDatabase.Load();
            }
            catch (Exception ex)
            {
                Logger.Log($"Error reloading ward database: {ex}");
                WardDatabaseFileWatcher.Retry();
            }
        }
    }

    [HarmonyPatch(typeof(ZNet), "OnDestroy")]
    public static class WardDatabaseZNetOnDestroyPatch
    {
        public static void Postfix()
        {
            WardDatabaseFileWatcher.Dispose();
        }
    }

    public static class WardDatabaseFileWatcher
    {
        private static FileSystemWatcher _watcher;

        private static readonly object _lock = new object();

        private static bool _pendingReload;
        private static long _lastChange;
        private static long _nextAttempt;

        private const int DebounceMilliseconds = 500;

        public static void Initialize(string filePath)
        {
            Dispose();

            filePath = Path.GetFullPath(filePath);

            _watcher = new FileSystemWatcher(
                Path.GetDirectoryName(filePath),
                Path.GetFileName(filePath));

            _watcher.NotifyFilter =
                NotifyFilters.LastWrite |
                NotifyFilters.Size |
                NotifyFilters.FileName;

            _watcher.Changed += OnChanged;
            _watcher.Created += OnChanged;
            _watcher.Renamed += OnRenamed;
            _watcher.Deleted += OnChanged;
            _watcher.Error += OnError;

            _watcher.EnableRaisingEvents = true;
        }

        private static void OnChanged(
            object sender,
            FileSystemEventArgs e)
        {
            MarkChanged();
        }

        private static void OnRenamed(
            object sender,
            RenamedEventArgs e)
        {
            MarkChanged();
        }

        private static void OnError(
            object sender,
            ErrorEventArgs e)
        {
            MarkChanged();
        }

        private static void MarkChanged()
        {
            lock (_lock)
            {
                _pendingReload = true;
                _lastChange = Stopwatch.GetTimestamp();
                _nextAttempt = 0;
            }
        }

        public static bool ConsumeChanges()
        {
            lock (_lock)
            {
                if (!_pendingReload)
                    return false;

                long now = Stopwatch.GetTimestamp();

                if (now < _nextAttempt)
                    return false;

                double elapsedMs =
                    (now - _lastChange) * 1000.0 /
                    Stopwatch.Frequency;

                if (elapsedMs < DebounceMilliseconds)
                    return false;

                _pendingReload = false;
                return true;
            }
        }

        public static void Retry()
        {
            lock (_lock)
            {
                _pendingReload = true;

                _nextAttempt = Stopwatch.GetTimestamp() +
                    Stopwatch.Frequency;
            }
        }

        public static void Dispose()
        {
            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;

                _watcher.Changed -= OnChanged;
                _watcher.Created -= OnChanged;
                _watcher.Renamed -= OnRenamed;
                _watcher.Deleted -= OnChanged;
                _watcher.Error -= OnError;

                _watcher.Dispose();
                _watcher = null;
            }

            lock (_lock)
            {
                _pendingReload = false;
                _lastChange = 0;
                _nextAttempt = 0;
            }
        }
    }
}