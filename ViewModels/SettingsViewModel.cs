using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Windows.ApplicationModel;
using TypeHeat.Services;
using TypeHeat.Rendering;

namespace TypeHeat.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly SettingsService _settings;
        private readonly StartupService _startup;
        private readonly MainViewModel _mainVm;

        [ObservableProperty]
        private int _selectedLayoutIndex;

        [ObservableProperty]
        private int _selectedAutoSaveIndex;

        [ObservableProperty]
        private bool _useLogScale;

        [ObservableProperty]
        private bool _startupEnabled;

        [ObservableProperty]
        private string _startupStatusText = "";

        [ObservableProperty]
        private int _selectedLanguageIndex;

        [ObservableProperty]
        private int _selectedCloseBehaviorIndex;

        public List<string> LayoutOptions { get; } = new()
        {
            "104 ANSI (全尺寸)",
            "87 TKL (无小键盘)",
            "75% (紧凑)",
            "65% (含方向键)",
            "60% (迷你)"
        };

        public List<string> AutoSaveOptions { get; } = new()
        {
            "1 分钟", "3 分钟", "5 分钟", "10 分钟", "15 分钟", "30 分钟", "关闭"
        };

        public List<string> LanguageOptions { get; } = new()
        {
            "跟随系统", "简体中文", "English", "繁體中文"
        };

        public List<string> CloseBehaviorOptions { get; } = new()
        {
            "每次询问", "最小化到后台继续记录", "直接退出"
        };

        private static readonly string[] CloseBehaviorCodes = { "ask", "minimize", "exit" };

        private static readonly string[] LanguageCodes = { "auto", "zh-CN", "en-US", "zh-TW" };

        private static readonly int[] AutoSaveMinutes = { 1, 3, 5, 10, 15, 30, 0 };

        public SettingsViewModel(SettingsService settings, StartupService startup, MainViewModel mainVm)
        {
            _settings = settings;
            _startup = startup;
            _mainVm = mainVm;

            var layoutType = LayoutManager.Parse(_settings.Current.Layout);
            SelectedLayoutIndex = layoutType switch
            {
                LayoutManager.LayoutType.Ansi104 => 0,
                LayoutManager.LayoutType.Tkl87 => 1,
                LayoutManager.LayoutType.Compact75 => 2,
                LayoutManager.LayoutType.Compact65 => 3,
                LayoutManager.LayoutType.Mini60 => 4,
                _ => 0
            };

            int autoSave = _settings.Current.AutoSaveMinutes;
            SelectedAutoSaveIndex = autoSave switch
            {
                1 => 0, 3 => 1, 5 => 2, 10 => 3, 15 => 4, 30 => 5, 0 => 6, _ => 2
            };

            UseLogScale = _settings.Current.UseLogScale;
            StartupEnabled = _settings.Current.StartupEnabled;
            SelectedLanguageIndex = _settings.Current.Language switch
            {
                "zh-CN" => 1,
                "en-US" => 2,
                "zh-TW" => 3,
                _ => 0
            };
            SelectedCloseBehaviorIndex = _settings.Current.CloseBehavior switch
            {
                "minimize" => 1,
                "exit" => 2,
                _ => 0
            };

            _ = LoadStartupStatusAsync();
        }

        public async Task LoadStartupStatusAsync()
        {
            try
            {
                var state = await _startup.GetStatusAsync();
                StartupStatusText = state switch
                {
                    StartupTaskState.Disabled => "未启用",
                    StartupTaskState.Enabled => "已启用",
                    StartupTaskState.DisabledByUser => "已被系统设置关闭",
                    _ => "未知"
                };
            }
            catch
            {
                StartupStatusText = "不可用";
            }
        }

        public void ApplyLayout(int index)
        {
            var type = index switch
            {
                0 => LayoutManager.LayoutType.Ansi104,
                1 => LayoutManager.LayoutType.Tkl87,
                2 => LayoutManager.LayoutType.Compact75,
                3 => LayoutManager.LayoutType.Compact65,
                4 => LayoutManager.LayoutType.Mini60,
                _ => LayoutManager.LayoutType.Ansi104
            };
            _mainVm.SwitchLayout(type);
        }

        public void ApplyAutoSave(int index)
        {
            if (index < 0 || index >= AutoSaveMinutes.Length) return;
            int minutes = AutoSaveMinutes[index];
            _settings.Update(s => s.AutoSaveMinutes = minutes);
            App.Current.SetAutoSaveInterval(minutes);
        }

        public void ApplyLanguage(int index)
        {
            if (index < 0 || index >= LanguageCodes.Length) return;
            var language = LanguageCodes[index];
            _settings.Update(s => s.Language = language);
            App.Current.ApplyLanguage(language);
        }

        public void ApplyCloseBehavior(int index)
        {
            if (index < 0 || index >= CloseBehaviorCodes.Length) return;
            _settings.Update(s => s.CloseBehavior = CloseBehaviorCodes[index]);
        }

        public void ApplyScale(bool useLog)
        {
            _settings.Update(s => s.UseLogScale = useLog);
            _mainVm.UseLogScale = useLog;
        }

        public async Task ToggleStartupAsync(bool enable)
        {
            if (enable)
            {
                bool ok = await _startup.EnableAsync();
                StartupEnabled = ok;
                _settings.Update(s => s.StartupEnabled = ok);
            }
            else
            {
                await _startup.DisableAsync();
                StartupEnabled = false;
                _settings.Update(s => s.StartupEnabled = false);
            }
            await LoadStartupStatusAsync();
        }
    }
}
