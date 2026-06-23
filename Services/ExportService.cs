using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Text;
using Windows.Foundation;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using TypeHeat.Models;
using TypeHeat.Rendering;

namespace TypeHeat.Services
{
    /// <summary>
    /// 导出服务：热力图 PNG + 统计数据 CSV
    /// </summary>
    public class ExportService
    {
        private readonly HeatmapColorMapper _colorMapper = new();

        /// <summary>
        /// 导出热力图为 PNG（使用 Win2D 离屏渲染）
        /// </summary>
        public async Task<bool> ExportHeatmapPngAsync(KeyboardLayout layout, Dictionary<int, long> keyCounts, bool useLogScale)
        {
            try
            {
                var picker = new FileSavePicker();
                picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
                picker.SuggestedFileName = $"typeheat_{DateTime.Now:yyyyMMdd_HHmmss}";
                picker.FileTypeChoices.Add("PNG Image", new[] { ".png" });

                var file = await PickFileAsync(picker);
                if (file == null) return false;

                const double keySize = 48;
                const double keyGap = 4;
                double width = layout.TotalWidth * (keySize + keyGap) + 40;
                double height = layout.TotalHeight * (keySize + keyGap) + 80;

                var device = CanvasDevice.GetSharedDevice();
                using var renderTarget = new CanvasRenderTarget(device, (float)width, (float)height, 96);
                using var ds = renderTarget.CreateDrawingSession();

                // 背景
                ds.Clear(Color.FromArgb(255, 30, 30, 46));

                long maxCount = keyCounts.Values.Count > 0 ? keyCounts.Values.Max() : 0;

                // 标题
                using var titleFormat = new CanvasTextFormat
                {
                    FontSize = 20,
                    FontWeight = Microsoft.UI.Text.FontWeights.Bold
                };
                ds.DrawText("TypeHeat Heatmap", new Rect(20, 15, width - 40, 30), Microsoft.UI.Colors.White, titleFormat);

                // 按键
                using var keyFormat = new CanvasTextFormat
                {
                    FontSize = 11,
                    HorizontalAlignment = CanvasHorizontalAlignment.Center,
                    VerticalAlignment = CanvasVerticalAlignment.Center
                };

                foreach (var key in layout.Keys)
                {
                    long count = keyCounts.TryGetValue(key.VkCode, out var c) ? c : 0;
                    var color = _colorMapper.MapToColor(count, maxCount, useLogScale);
                    var labelColor = _colorMapper.GetLabelColor(color);

                    double x = key.X * (keySize + keyGap) + 20;
                    double y = key.Y * (keySize + keyGap) + 55;
                    double w = key.Width * keySize + (key.Width - 1) * keyGap;
                    double h = key.Height * keySize + (key.Height - 1) * keyGap;

                    var rect = new Rect(x, y, w, h);
                    ds.FillRoundedRectangle(rect, 5, 5, color);
                    ds.DrawRoundedRectangle(rect, 5, 5, Color.FromArgb(255, 50, 50, 70), 0.5f);
                    ds.DrawText(key.Label, rect, labelColor, keyFormat);
                }

                using var stream = await file.OpenAsync(FileAccessMode.ReadWrite);
                await renderTarget.SaveAsync(stream, CanvasBitmapFileFormat.Png);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 导出统计数据为 CSV
        /// </summary>
        public async Task<bool> ExportStatsCsvAsync(KeyboardLayout layout, Dictionary<int, long> keyCounts, long totalAllTime)
        {
            try
            {
                var picker = new FileSavePicker();
                picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
                picker.SuggestedFileName = $"typeheat_stats_{DateTime.Now:yyyyMMdd_HHmmss}";
                picker.FileTypeChoices.Add("CSV File", new[] { ".csv" });

                var file = await PickFileAsync(picker);
                if (file == null) return false;

                var sb = new StringBuilder();
                sb.AppendLine("VkCode,Label,Count,Percentage");
                long total = totalAllTime > 0 ? totalAllTime : 1;
                foreach (var kvp in keyCounts.OrderByDescending(k => k.Value))
                {
                    string label = layout.Keys.FirstOrDefault(k => k.VkCode == kvp.Key)?.Label ?? $"VK_{kvp.Key:X2}";
                    double pct = (double)kvp.Value / total * 100;
                    sb.AppendLine($"0x{kvp.Key:X2},{EscapeCsv(label)},{kvp.Value},{pct:F2}");
                }

                using var stream = await file.OpenAsync(FileAccessMode.ReadWrite);
                using var dataWriter = new Windows.Storage.Streams.DataWriter(stream);
                dataWriter.WriteString(sb.ToString());
                await dataWriter.StoreAsync();
                await stream.FlushAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string EscapeCsv(string field)
        {
            if (field.Contains(',') || field.Contains('"'))
                return $"\"{field.Replace("\"", "\"\"")}\"";
            return field;
        }

        private static async Task<StorageFile?> PickFileAsync(FileSavePicker picker)
        {
            // WinUI3 需要用窗口句柄初始化 picker
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindowInstance);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            return await picker.PickSaveFileAsync();
        }
    }
}
