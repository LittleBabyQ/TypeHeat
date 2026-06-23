using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using TypeHeat.Models;
using TypeHeat.Services;
using TypeHeat.Rendering;

namespace TypeHeat.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly StatisticsService _statistics;
        private readonly StorageService _storage;
        private readonly SettingsService _settings;

        [ObservableProperty]
        private long _totalAllTime;

        [ObservableProperty]
        private long _totalToday;

        [ObservableProperty]
        private string _topKeyLabel = "-";

        [ObservableProperty]
        private long _topKeyCount;

        [ObservableProperty]
        private string _runningTime = "0m";

        [ObservableProperty]
        private int[] _hourlyCounts = new int[24];

        [ObservableProperty]
        private Dictionary<int, long> _keyCounts = new();

        [ObservableProperty]
        private bool _useLogScale = true;

        [ObservableProperty]
        private bool _isPaused;

        [ObservableProperty]
        private KeyboardLayout _currentLayout;

        [ObservableProperty]
        private LayoutManager.LayoutType _layoutType;

        public MainViewModel(StatisticsService statistics, StorageService storage, SettingsService settings)
        {
            _statistics = statistics;
            _storage = storage;
            _settings = settings;

            LayoutType = LayoutManager.Parse(_settings.Current.Layout);
            CurrentLayout = LayoutManager.GetLayout(LayoutType);
            UseLogScale = _settings.Current.UseLogScale;
            IsPaused = _settings.Current.Paused;
            Refresh();
        }

        public void Refresh()
        {
            TotalAllTime = _statistics.GetTotalAllTime();
            TotalToday = _statistics.GetTotalToday();
            HourlyCounts = _statistics.GetHourlyCounts();
            KeyCounts = _statistics.GetKeyCounts();

            var top = _statistics.GetTopKeys(1);
            if (top.Count > 0)
            {
                TopKeyCount = top[0].Value;
                TopKeyLabel = VkCodeToLabel(top[0].Key);
            }
            else
            {
                TopKeyCount = 0;
                TopKeyLabel = "-";
            }

            var createdAt = _storage.GetCreatedAt();
            var duration = DateTime.UtcNow - createdAt;
            RunningTime = duration.TotalHours >= 1
                ? $"{(int)duration.TotalHours}h {duration.Minutes}m"
                : $"{duration.Minutes}m";
        }

        public void SwitchLayout(LayoutManager.LayoutType type)
        {
            LayoutType = type;
            CurrentLayout = LayoutManager.GetLayout(type);
            _settings.Update(s => s.Layout = type.ToString());
        }

        public void ToggleScale()
        {
            UseLogScale = !UseLogScale;
            _settings.Update(s => s.UseLogScale = UseLogScale);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            _settings.Update(s => s.Paused = paused);
        }

        public void ResetData()
        {
            _statistics.Reset();
            _storage.Reset();
            Refresh();
        }

        public static string VkCodeToLabel(int vkCode)
        {
            var labelMap = new Dictionary<int, string>
            {
                { 0x01, "Esc" }, { 0x20, "Space" }, { 0x0D, "Enter" },
                { 0x08, "Backspace" }, { 0x09, "Tab" }, { 0x14, "CapsLock" },
                { 0xA0, "L-Shift" }, { 0xA1, "R-Shift" },
                { 0xA2, "L-Ctrl" }, { 0xA3, "R-Ctrl" },
                { 0xA4, "L-Alt" }, { 0xA5, "R-Alt" },
                { 0x5B, "L-Win" }, { 0x5C, "R-Win" },
                { 0xFF, "Fn" },
            };
            if (labelMap.TryGetValue(vkCode, out var label)) return label;
            if (vkCode >= 0x41 && vkCode <= 0x5A) return ((char)vkCode).ToString();
            if (vkCode >= 0x30 && vkCode <= 0x39) return ((char)vkCode).ToString();
            if (vkCode >= 0x70 && vkCode <= 0x7B) return $"F{vkCode - 0x6F}";
            return $"VK_{vkCode:X2}";
        }
    }
}
