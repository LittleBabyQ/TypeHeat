using Microsoft.UI.Xaml;
using TypeHeat.Services;
using Windows.Globalization;

namespace TypeHeat
{
    public partial class App : Application
    {
        public static new App Current => (App)Application.Current;
        public static Views.MainWindow? MainWindowInstance { get; private set; }

        public StatisticsService Statistics { get; } = new();
        public KeyboardHookService? KeyboardHook { get; private set; }
        public StorageService Storage { get; } = new();
        public StartupService Startup { get; } = new();
        public SettingsService Settings { get; } = new();
        public ExportService Exporter { get; } = new();

        private Views.MainWindow? _mainWindow;
        private System.Threading.Timer? _autoSaveTimer;
        private bool _isExiting;

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            Settings.Load();
            ApplyLanguage(Settings.Current.Language);
            Storage.Load();
            foreach (var kvp in Storage.GetKeyCounts())
            {
                Statistics.RestoreKeyCount(kvp.Key, kvp.Value);
            }
            Statistics.RestoreDailyData(Storage.GetLastResetDate(), Storage.GetTotalToday(), Storage.GetHourlyCounts());

            KeyboardHook = new KeyboardHookService(Statistics.RecordKey);
            if (Settings.Current.Paused)
                KeyboardHook.Pause();
            KeyboardHook.Start();

            StartAutoSave(Settings.Current.AutoSaveMinutes);

            _mainWindow = new Views.MainWindow();
            MainWindowInstance = _mainWindow;
            _mainWindow.ViewModel = new ViewModels.MainViewModel(Statistics, Storage, Settings);
            _mainWindow.Activate();
        }

        public void StartAutoSave(int minutes)
        {
            _autoSaveTimer?.Dispose();
            if (minutes <= 0) return;

            _autoSaveTimer = new System.Threading.Timer(
                _ => _mainWindow?.DispatcherQueue.TryEnqueue(() =>
                {
                    SaveNow();
                }),
                null,
                TimeSpan.FromMinutes(minutes),
                TimeSpan.FromMinutes(minutes));
        }

        public void SetAutoSaveInterval(int minutes) => StartAutoSave(minutes);

        public void ApplyLanguage(string language)
        {
            ApplicationLanguages.PrimaryLanguageOverride = language == "auto" ? string.Empty : language;
        }

        public void SaveNow()
        {
            Storage.UpdateKeyCounts(Statistics.GetKeyCounts());
            Storage.UpdateDailyData(Statistics.GetLastResetDate(), Statistics.GetTotalToday(), Statistics.GetHourlyCounts());
            Storage.Save();
        }

        public void SetPaused(bool paused)
        {
            if (paused) KeyboardHook?.Pause();
            else KeyboardHook?.Resume();
        }

        public void ExitApp()
        {
            if (_isExiting) return;
            _isExiting = true;
            SaveNow();
            KeyboardHook?.Dispose();
            KeyboardHook = null;
            _autoSaveTimer?.Dispose();
            _autoSaveTimer = null;
            _mainWindow = null;
            MainWindowInstance = null;
            this.Exit();
        }
    }
}
