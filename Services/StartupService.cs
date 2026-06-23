using System;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace TypeHeat.Services
{
    /// <summary>
    /// 开机自启服务（MSIX StartupTask）
    /// 默认不自启，用户在设置页主动开启
    /// </summary>
    public class StartupService
    {
        private const string TaskId = "TypeHeatStartup";

        public async Task<StartupTaskState> GetStatusAsync()
        {
            try
            {
                var task = await StartupTask.GetAsync(TaskId);
                return task.State;
            }
            catch
            {
                return StartupTaskState.Disabled;
            }
        }

        public async Task<bool> EnableAsync()
        {
            try
            {
                var task = await StartupTask.GetAsync(TaskId);
                var result = await task.RequestEnableAsync();
                return result == StartupTaskState.Enabled;
            }
            catch
            {
                return false;
            }
        }

        public async Task DisableAsync()
        {
            try
            {
                var task = await StartupTask.GetAsync(TaskId);
                task.Disable();
            }
            catch { }
        }
    }
}
