using System;
using System.Collections.Generic;
using TypeHeat.Models;

namespace TypeHeat.Rendering
{
    /// <summary>
    /// 键盘布局管理器：支持 104 ANSI / 87 TKL / 75% / 65% / 60% 五种配列
    /// 用户在设置页选择，持久化到本地配置
    /// </summary>
    public static class LayoutManager
    {
        public enum LayoutType
        {
            Ansi104,
            Tkl87,
            Compact75,
            Compact65,
            Mini60
        }

        public static readonly Dictionary<LayoutType, string> LayoutNames = new()
        {
            { LayoutType.Ansi104, "104 ANSI (全尺寸)" },
            { LayoutType.Tkl87, "87 TKL (无小键盘)" },
            { LayoutType.Compact75, "75% (紧凑)" },
            { LayoutType.Compact65, "65% (含方向键)" },
            { LayoutType.Mini60, "60% (迷你)" },
        };

        public static KeyboardLayout GetLayout(LayoutType type) => type switch
        {
            LayoutType.Ansi104 => Ansi104Layout.GetLayout(),
            LayoutType.Tkl87 => Tkl87Layout.GetLayout(),
            LayoutType.Compact75 => Compact75Layout.GetLayout(),
            LayoutType.Compact65 => Compact65Layout.GetLayout(),
            LayoutType.Mini60 => Mini60Layout.GetLayout(),
            _ => Ansi104Layout.GetLayout()
        };

        public static LayoutType Parse(string? str) => str switch
        {
            "Ansi104" => LayoutType.Ansi104,
            "Tkl87" => LayoutType.Tkl87,
            "Compact75" => LayoutType.Compact75,
            "Compact65" => LayoutType.Compact65,
            "Mini60" => LayoutType.Mini60,
            _ => LayoutType.Ansi104
        };

        public static string ToString(LayoutType type) => type.ToString();
    }
}
