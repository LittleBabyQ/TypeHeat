using System;
using System.Collections.Generic;
using System.Linq;

namespace TypeHeat.Models
{
    public class KeyStat
    {
        public int VkCode { get; set; }
        public long Count { get; set; }
        public string Label { get; set; } = string.Empty;
        public double Percentage { get; set; }
    }

    public class KeyDef
    {
        public int VkCode { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; } = 1.0;
        public double Height { get; set; } = 1.0;
        public string Label { get; set; } = string.Empty;
    }

    public class KeyboardLayout
    {
        public string Name { get; set; } = string.Empty;
        public List<KeyDef> Keys { get; set; } = new();
        public double TotalWidth { get; set; }
        public double TotalHeight { get; set; }
    }

    public class SessionData
    {
        public string Version { get; set; } = "1.0";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        public long TotalAllTime { get; set; }
        public Dictionary<string, long> KeyCounts { get; set; } = new();
        public DateTime LastResetDate { get; set; } = DateTime.Today;
        public long TotalToday { get; set; }
        public int[] HourlyCounts { get; set; } = new int[24];
    }
}
