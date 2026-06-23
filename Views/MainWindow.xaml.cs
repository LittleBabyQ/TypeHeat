using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using TypeHeat.Models;
using TypeHeat.Rendering;
using TypeHeat.ViewModels;
using Windows.UI;
using Windows.Graphics;
using WinRT.Interop;
using H.NotifyIcon;
using Microsoft.UI.Windowing;
using System.Diagnostics;
using System.IO;

namespace TypeHeat.Views
{
    public sealed partial class MainWindow : Window
    {
        private MainViewModel? _vm;
        private SettingsViewModel? _settingsVm;
        private readonly HeatmapColorMapper _colorMapper = new();
        private TaskbarIcon? _trayIcon;
        private bool _isRealExit;
        private const double KeySize = 40;
        private const double KeyGap = 3;

        public MainViewModel? ViewModel
        {
            get => _vm;
            set
            {
                _vm = value;
                if (_vm != null && this.Content != null)
                {
                    _settingsVm = new SettingsViewModel(App.Current.Settings, App.Current.Startup, _vm);
                    SettingsPanel.ViewModel = _settingsVm;
                    UpdatePauseButton();
                    RefreshView();
                }
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private void ResizeWindow(int width, int height)
        {
            try
            {
                var hwnd = WindowNative.GetWindowHandle(this);
                var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
                appWindow.Resize(new SizeInt32(width, height));
            }
            catch { }
        }

        public MainWindow()
        {
            this.InitializeComponent();
            this.ExtendsContentIntoTitleBar = false;
            ResizeWindow(1920, 1080);
            this.AppWindow.Closing += AppWindow_Closing;
            SetupTrayIcon();
        }

        private void SetupTrayIcon()
        {
            try
            {
                var menu = new MenuFlyout();

                var openItem = new MenuFlyoutItem
                {
                    Text = "打开 TypeHeat",
                    Command = new RelayCommand(ShowFromTray)
                };
                menu.Items.Add(openItem);

                var pauseItem = new MenuFlyoutItem { Text = GetPauseMenuText() };
                pauseItem.Command = new RelayCommand(() => ToggleRecordingFromTray(pauseItem));
                menu.Items.Add(pauseItem);

                menu.Items.Add(new MenuFlyoutSeparator());

                var exitItem = new MenuFlyoutItem
                {
                    Text = "直接退出",
                    Command = new RelayCommand(ExitFromTray)
                };
                menu.Items.Add(exitItem);

                _trayIcon = new TaskbarIcon
                {
                    ToolTipText = "TypeHeat — 正在后台记录键盘频率",
                    Icon = new System.Drawing.Icon(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "TypeHeat.ico")),
                    LeftClickCommand = new RelayCommand(ShowFromTray),
                    NoLeftClickDelay = true,
                    ContextFlyout = menu,
                };
                _trayIcon.ForceCreate(false);
            }
            catch { }
        }

        private string GetPauseMenuText()
        {
            return _vm?.IsPaused == true ? "恢复记录" : "暂停记录";
        }

        private void ToggleRecordingFromTray(MenuFlyoutItem pauseItem)
        {
            this.DispatcherQueue.TryEnqueue(() =>
            {
                if (_vm == null) return;
                var newPaused = !_vm.IsPaused;
                _vm.SetPaused(newPaused);
                App.Current.SetPaused(newPaused);
                pauseItem.Text = GetPauseMenuText();
                UpdatePauseButton();
                RefreshView();
            });
        }

        private void ShowFromTray()
        {
            this.DispatcherQueue.TryEnqueue(() =>
            {
                this.Show();
                var hwnd = WindowNative.GetWindowHandle(this);
                SetForegroundWindow(hwnd);
                RefreshView();
            });
        }

        private async void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
        {
            if (_isRealExit) return;

            var behavior = App.Current.Settings.Current.CloseBehavior;
            if (behavior == "minimize")
            {
                args.Cancel = true;
                App.Current.SaveNow();
                this.Hide();
                return;
            }

            if (behavior == "exit")
            {
                _isRealExit = true;
                App.Current.ExitApp();
                return;
            }

            args.Cancel = true;
            var dontAskAgain = new CheckBox { Content = "下次不再询问" };
            var panel = new StackPanel { Spacing = 12 };
            panel.Children.Add(new TextBlock
            {
                Text = "关闭窗口后，TypeHeat 只有继续在后台运行才会记录按键。你想怎么处理？",
                TextWrapping = TextWrapping.Wrap
            });
            panel.Children.Add(dontAskAgain);

            var dialog = new ContentDialog
            {
                Title = "关闭 TypeHeat？",
                Content = panel,
                PrimaryButtonText = "最小化后台运行",
                SecondaryButtonText = "直接退出",
                CloseButtonText = "取消",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                if (dontAskAgain.IsChecked == true)
                    App.Current.Settings.Update(s => s.CloseBehavior = "minimize");
                App.Current.SaveNow();
                this.Hide();
            }
            else if (result == ContentDialogResult.Secondary)
            {
                if (dontAskAgain.IsChecked == true)
                    App.Current.Settings.Update(s => s.CloseBehavior = "exit");
                _isRealExit = true;
                App.Current.ExitApp();
            }
        }

        public void ExitFromTray()
        {
            _isRealExit = true;
            _trayIcon?.Dispose();
            App.Current.ExitApp();
        }

        public void RefreshView()
        {
            if (_vm == null) return;
            _vm.Refresh();

            TotalAllTimeText.Text = _vm.TotalAllTime.ToString("N0");
            TotalTodayText.Text = _vm.TotalToday.ToString("N0");
            TopKeyText.Text = _vm.TopKeyCount > 0 ? _vm.TopKeyLabel : "-";
            RunningTimeText.Text = _vm.RunningTime;

            DrawHeatmap();
            DrawHourlyChart();
            UpdateStatusBar();
        }

        private void DrawHeatmap()
        {
            if (_vm == null) return;
            HeatmapCanvas.Children.Clear();

            var layout = _vm.CurrentLayout;
            HeatmapCanvas.Width = layout.TotalWidth * (KeySize + KeyGap) - KeyGap;
            HeatmapCanvas.Height = layout.TotalHeight * (KeySize + KeyGap) - KeyGap;
            var keyCounts = _vm.KeyCounts;
            long maxCount = keyCounts.Values.Count > 0 ? keyCounts.Values.Max() : 0;
            bool useLog = _vm.UseLogScale;

            foreach (var key in layout.Keys)
            {
                long count = keyCounts.TryGetValue(key.VkCode, out var c) ? c : 0;
                var color = _colorMapper.MapToColor(count, maxCount, useLog);
                var labelColor = _colorMapper.GetLabelColor(color);

                double x = key.X * (KeySize + KeyGap);
                double y = key.Y * (KeySize + KeyGap);
                double w = key.Width * KeySize + (key.Width - 1) * KeyGap;
                double h = key.Height * KeySize + (key.Height - 1) * KeyGap;

                var rect = new Rectangle
                {
                    Width = w,
                    Height = h,
                    Fill = new SolidColorBrush(color),
                    RadiusX = 5,
                    RadiusY = 5,
                    Stroke = new SolidColorBrush(Color.FromArgb(255, 50, 50, 70)),
                    StrokeThickness = 0.5,
                };

                double percentage = maxCount > 0 ? (double)count / maxCount * 100 : 0;
                ToolTipService.SetToolTip(rect, $"{key.Label}: {count:N0} ({percentage:F1}%)");

                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                HeatmapCanvas.Children.Add(rect);

                var label = new TextBlock
                {
                    Text = key.Label,
                    Foreground = new SolidColorBrush(labelColor),
                    FontSize = key.Label.Length > 3 ? 9 : 11,
                    FontWeight = Microsoft.UI.Text.FontWeights.Medium,
                };

                Canvas.SetLeft(label, x + w / 2 - 12);
                Canvas.SetTop(label, y + h / 2 - 8);
                HeatmapCanvas.Children.Add(label);
            }
        }

        private void DrawHourlyChart()
        {
            if (_vm == null) return;
            HourlyCanvas.Children.Clear();

            var hourly = _vm.HourlyCounts;
            if (hourly == null || hourly.All(h => h == 0)) return;

            int maxHourly = hourly.Max();
            if (maxHourly == 0) return;

            double canvasWidth = HourlyCanvas.Width;
            double canvasHeight = HourlyCanvas.Height;
            double barWidth = canvasWidth / 24;

            for (int i = 0; i < 24; i++)
            {
                double barHeight = (double)hourly[i] / maxHourly * (canvasHeight - 4);
                if (barHeight < 1 && hourly[i] > 0) barHeight = 1;

                var color = _colorMapper.MapToColor(hourly[i], maxHourly, true);
                var bar = new Rectangle
                {
                    Width = barWidth - 2,
                    Height = Math.Max(barHeight, 1),
                    Fill = new SolidColorBrush(color),
                    RadiusX = 2,
                    RadiusY = 2,
                };

                ToolTipService.SetToolTip(bar, $"{i:00}:00 — {hourly[i]:N0}");
                Canvas.SetLeft(bar, i * barWidth + 1);
                Canvas.SetTop(bar, canvasHeight - barHeight);
                HourlyCanvas.Children.Add(bar);
            }
        }

        private void UpdatePauseButton()
        {
            if (_vm == null) return;
            if (_vm.IsPaused)
            {
                PauseBtn.Content = "▶ 恢复";
                StatusText.Text = "⏸ 已暂停";
                StatusText.Foreground = new SolidColorBrush(Color.FromArgb(255, 0xFF, 0xCC, 0x66));
            }
            else
            {
                PauseBtn.Content = "⏸ 暂停";
                StatusText.Text = "● 记录中";
                StatusText.Foreground = new SolidColorBrush(Color.FromArgb(255, 0x66, 0xDD, 0x88));
            }
        }

        private void UpdateStatusBar()
        {
            if (_vm == null) return;
            if (_vm.IsPaused) return; // 保持暂停状态
            StatusText.Text = $"● 记录中 | 今日 {_vm.TotalToday:N0} 次";
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_vm == null) return;
            bool newPaused = !_vm.IsPaused;
            _vm.SetPaused(newPaused);
            App.Current.SetPaused(newPaused);
            UpdatePauseButton();
        }

        private void NavMainBtn_Click(object sender, RoutedEventArgs e)
        {
            HeatmapPage.Visibility = Visibility.Visible;
            SettingsPanel.Visibility = Visibility.Collapsed;
            RefreshView();
        }

        private void NavSettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            HeatmapPage.Visibility = Visibility.Collapsed;
            SettingsPanel.Visibility = Visibility.Visible;
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e) => RefreshView();

        private void ScaleCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null || ScaleCombo.SelectedIndex < 0) return;
            _vm.UseLogScale = ScaleCombo.SelectedIndex == 0;
            DrawHeatmap();
        }
    }

    /// <summary>
    /// 简单 RelayCommand 用于托盘图标点击
    /// </summary>
    public class RelayCommand : System.Windows.Input.ICommand
    {
        private readonly Action _action;
        public RelayCommand(Action action) => _action = action;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _action();
    }
}
