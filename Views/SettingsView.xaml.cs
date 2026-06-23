using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TypeHeat.ViewModels;

namespace TypeHeat.Views
{
    public sealed partial class SettingsView : Page
    {
        private SettingsViewModel? _vm;
        private bool _isInitializing;

        public SettingsViewModel? ViewModel
        {
            get => _vm;
            set
            {
                _vm = value;
                if (_vm != null) InitializeFromViewModel();
            }
        }

        public SettingsView()
        {
            this.InitializeComponent();
        }

        private void InitializeFromViewModel()
        {
            if (_vm == null) return;

            _isInitializing = true;

            LayoutCombo.ItemsSource = _vm.LayoutOptions;
            LayoutCombo.SelectedIndex = _vm.SelectedLayoutIndex;

            AutoSaveCombo.ItemsSource = _vm.AutoSaveOptions;
            AutoSaveCombo.SelectedIndex = _vm.SelectedAutoSaveIndex;

            LanguageCombo.ItemsSource = _vm.LanguageOptions;
            LanguageCombo.SelectedIndex = _vm.SelectedLanguageIndex;

            CloseBehaviorCombo.ItemsSource = _vm.CloseBehaviorOptions;
            CloseBehaviorCombo.SelectedIndex = _vm.SelectedCloseBehaviorIndex;

            if (_vm.UseLogScale)
                ScaleRadio.SelectedIndex = 0;
            else
                ScaleRadio.SelectedIndex = 1;

            StartupToggle.IsOn = _vm.StartupEnabled;
            StartupStatus.Text = _vm.StartupStatusText;

            _isInitializing = false;
        }

        private void LayoutCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || _vm == null || LayoutCombo.SelectedIndex < 0) return;
            _vm.ApplyLayout(LayoutCombo.SelectedIndex);
        }

        private void ScaleRadio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || _vm == null || ScaleRadio.SelectedIndex < 0) return;
            _vm.ApplyScale(ScaleRadio.SelectedIndex == 0);
        }

        private void AutoSaveCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || _vm == null || AutoSaveCombo.SelectedIndex < 0) return;
            _vm.ApplyAutoSave(AutoSaveCombo.SelectedIndex);
        }

        private async void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || _vm == null || LanguageCombo.SelectedIndex < 0) return;
            _vm.ApplyLanguage(LanguageCombo.SelectedIndex);
            await ShowResultDialog(true, "语言设置", "语言设置已保存。重新打开应用后可完整生效。");
        }

        private void CloseBehaviorCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || _vm == null || CloseBehaviorCombo.SelectedIndex < 0) return;
            _vm.ApplyCloseBehavior(CloseBehaviorCombo.SelectedIndex);
        }

        private async void StartupToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (_isInitializing || _vm == null) return;
            await _vm.ToggleStartupAsync(StartupToggle.IsOn);
            StartupStatus.Text = _vm.StartupStatusText;
        }

        private async void ExportPng_Click(object sender, RoutedEventArgs e)
        {
            if (_vm == null) return;
            var mainVm = App.MainWindowInstance?.ViewModel;
            if (mainVm == null) return;

            var exporter = App.Current.Exporter;
            bool ok = await exporter.ExportHeatmapPngAsync(mainVm.CurrentLayout, mainVm.KeyCounts, mainVm.UseLogScale);
            await ShowResultDialog(ok, "PNG 导出", ok ? "导出成功" : "导出失败");
        }

        private async void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var mainVm = App.MainWindowInstance?.ViewModel;
            if (mainVm == null) return;

            var exporter = App.Current.Exporter;
            bool ok = await exporter.ExportStatsCsvAsync(mainVm.CurrentLayout, mainVm.KeyCounts, mainVm.TotalAllTime);
            await ShowResultDialog(ok, "CSV 导出", ok ? "导出成功" : "导出失败");
        }

        private async void Reset_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new ContentDialog
            {
                Title = "重置所有数据",
                Content = "此操作将清除所有按键统计记录，不可恢复。确定继续吗？",
                PrimaryButtonText = "确定重置",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await dlg.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                var mainVm = App.MainWindowInstance?.ViewModel;
                mainVm?.ResetData();
            }
        }

        private async System.Threading.Tasks.Task ShowResultDialog(bool ok, string title, string message)
        {
            var dlg = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "确定",
                XamlRoot = this.XamlRoot
            };
            await dlg.ShowAsync();
        }
    }
}
