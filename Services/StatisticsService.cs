using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace TypeHeat.Services
{
    public class StatisticsService
    {
        private readonly ConcurrentDictionary<int, long> _keyCounts = new();
        private long _totalToday;
        private readonly int[] _hourlyCounts = new int[24];
        private DateTime _lastResetDate = DateTime.Today;
        private readonly object _dailyLock = new();

        public void RecordKey(int vkCode)
        {
            CheckDailyReset();
            _keyCounts.AddOrUpdate(vkCode, 1, (_, count) => count + 1);
            Interlocked.Increment(ref _totalToday);
            int hour = DateTime.Now.Hour;
            Interlocked.Increment(ref _hourlyCounts[hour]);
        }

        public void RestoreKeyCount(int vkCode, long count)
        {
            _keyCounts[vkCode] = count;
        }

        public void RestoreDailyData(DateTime lastResetDate, long totalToday, int[]? hourlyCounts)
        {
            lock (_dailyLock)
            {
                _lastResetDate = lastResetDate.Date;
                Array.Clear(_hourlyCounts, 0, 24);

                if (DateTime.Today > _lastResetDate)
                {
                    _lastResetDate = DateTime.Today;
                    _totalToday = 0;
                    return;
                }

                _totalToday = totalToday;
                if (hourlyCounts == null) return;

                for (int i = 0; i < Math.Min(24, hourlyCounts.Length); i++)
                    _hourlyCounts[i] = hourlyCounts[i];
            }
        }

        public void CheckDailyReset()
        {
            lock (_dailyLock)
            {
                if (DateTime.Today > _lastResetDate)
                {
                    _lastResetDate = DateTime.Today;
                    Array.Clear(_hourlyCounts, 0, 24);
                    _totalToday = 0;
                }
            }
        }

        public Dictionary<int, long> GetKeyCounts() => new(_keyCounts);

        public long GetTotalAllTime()
        {
            long total = 0;
            foreach (var kvp in _keyCounts) total += kvp.Value;
            return total;
        }

        public long GetTotalToday()
        {
            CheckDailyReset();
            return Interlocked.Read(ref _totalToday);
        }

        public int[] GetHourlyCounts()
        {
            CheckDailyReset();
            return (int[])_hourlyCounts.Clone();
        }

        public DateTime GetLastResetDate()
        {
            CheckDailyReset();
            return _lastResetDate;
        }

        public List<KeyValuePair<int, long>> GetTopKeys(int n) =>
            _keyCounts.OrderByDescending(kvp => kvp.Value).Take(n).ToList();

        public void Reset()
        {
            _keyCounts.Clear();
            _totalToday = 0;
            Array.Clear(_hourlyCounts, 0, 24);
            _lastResetDate = DateTime.Today;
        }
    }
}
