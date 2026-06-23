using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TypeHeat.Services
{
    /// <summary>
    /// 用户设置持久化：键盘布局、颜色映射、自动保存间隔、开机自启、暂停状态
    /// 存储位置：%LOCALAPPDATA%\TypeHeat\typeheat_settings.json
    /// </summary>
    public class AppSettings
    {
        [JsonPropertyName("layout")]
        public string Layout { get; set; } = "Ansi104";

        [JsonPropertyName("useLogScale")]
        public bool UseLogScale { get; set; } = true;

        [JsonPropertyName("autoSaveMinutes")]
        public int AutoSaveMinutes { get; set; } = 5;

        [JsonPropertyName("startupEnabled")]
        public bool StartupEnabled { get; set; } = false;

        [JsonPropertyName("paused")]
        public bool Paused { get; set; } = false;

        [JsonPropertyName("language")]
        public string Language { get; set; } = "auto";

        [JsonPropertyName("closeBehavior")]
        public string CloseBehavior { get; set; } = "ask";
    }

    public class SettingsService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private AppSettings _settings = new();
        private readonly string _filePath;

        public AppSettings Current => _settings;

        public event Action? SettingsChanged;

        public SettingsService()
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
            _filePath = Path.Combine(baseDir, "typeheat_settings.json");
        }

        public void Load()
        {
            if (!File.Exists(_filePath)) return;
            try
            {
                var json = File.ReadAllText(_filePath);
                _settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            }
            catch { _settings = new AppSettings(); }
        }

        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(_settings, JsonOptions);
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }

        public void Update(Action<AppSettings> updater)
        {
            updater(_settings);
            Save();
            SettingsChanged?.Invoke();
        }
    }
}
