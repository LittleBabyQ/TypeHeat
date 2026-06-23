using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TypeHeat.Models;

namespace TypeHeat.Services
{
    /// <summary>
    /// 本地存储：数据放在 %LOCALAPPDATA%\TypeHeat\typeheat_data.json
    /// 纯本地，无任何网络请求
    /// </summary>
    public class StorageService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private SessionData _data = new();
        private readonly string _filePath;

        public StorageService()
        {
            string baseDir;
            try
            {
                baseDir = Windows.Storage.ApplicationData.Current.LocalFolder.Path;
            }
            catch
            {
                baseDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TypeHeat");
                Directory.CreateDirectory(baseDir);
            }
            _filePath = Path.Combine(baseDir, "typeheat_data.json");
        }

        public void Load()
        {
            if (!File.Exists(_filePath)) { _data = new SessionData(); return; }
            try
            {
                var json = File.ReadAllText(_filePath);
                _data = JsonSerializer.Deserialize<SessionData>(json, JsonOptions) ?? new SessionData();
            }
            catch { _data = new SessionData(); }
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            _data.LastUpdated = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(_data, JsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public Dictionary<int, long> GetKeyCounts()
        {
            var result = new Dictionary<int, long>();
            foreach (var kvp in _data.KeyCounts)
            {
                if (int.TryParse(kvp.Key, out int vkCode))
                    result[vkCode] = kvp.Value;
            }
            return result;
        }

        public void UpdateKeyCounts(Dictionary<int, long> counts)
        {
            _data.KeyCounts.Clear();
            foreach (var kvp in counts)
                _data.KeyCounts[kvp.Key.ToString()] = kvp.Value;
            long total = 0;
            foreach (var v in counts.Values) total += v;
            _data.TotalAllTime = total;
        }

        public void UpdateDailyData(DateTime lastResetDate, long totalToday, int[] hourlyCounts)
        {
            _data.LastResetDate = lastResetDate.Date;
            _data.TotalToday = totalToday;
            _data.HourlyCounts = (int[])hourlyCounts.Clone();
        }

        public DateTime GetLastResetDate() => _data.LastResetDate;
        public long GetTotalToday() => _data.TotalToday;
        public int[] GetHourlyCounts() => (int[])(_data.HourlyCounts ?? new int[24]).Clone();

        public void Reset()
        {
            _data = new SessionData
            {
                CreatedAt = DateTime.UtcNow,
                LastResetDate = DateTime.Today
            };
            Save();
        }

        public DateTime GetCreatedAt() => _data.CreatedAt;
        public long GetTotalAllTime() => _data.TotalAllTime;
    }
}
