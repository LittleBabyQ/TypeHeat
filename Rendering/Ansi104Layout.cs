using System.Collections.Generic;
using TypeHeat.Models;

namespace TypeHeat.Rendering
{
    public static class Ansi104Layout
    {
        public static KeyboardLayout GetLayout()
        {
            var keys = new List<KeyDef>
            {
                // 功能键行
                new() { VkCode = 0x01, X = 0, Y = 0, Label = "Esc" },
                new() { VkCode = 0x70, X = 2, Y = 0, Label = "F1" },
                new() { VkCode = 0x71, X = 3, Y = 0, Label = "F2" },
                new() { VkCode = 0x72, X = 4, Y = 0, Label = "F3" },
                new() { VkCode = 0x73, X = 5, Y = 0, Label = "F4" },
                new() { VkCode = 0x74, X = 6.5, Y = 0, Label = "F5" },
                new() { VkCode = 0x75, X = 7.5, Y = 0, Label = "F6" },
                new() { VkCode = 0x76, X = 8.5, Y = 0, Label = "F7" },
                new() { VkCode = 0x77, X = 9.5, Y = 0, Label = "F8" },
                new() { VkCode = 0x78, X = 11, Y = 0, Label = "F9" },
                new() { VkCode = 0x79, X = 12, Y = 0, Label = "F10" },
                new() { VkCode = 0x7A, X = 13, Y = 0, Label = "F11" },
                new() { VkCode = 0x7B, X = 14, Y = 0, Label = "F12" },
                new() { VkCode = 0x2C, X = 15.5, Y = 0, Label = "Prt" },
                new() { VkCode = 0x91, X = 16.5, Y = 0, Label = "Scr" },
                new() { VkCode = 0x13, X = 17.5, Y = 0, Label = "Pause" },

                // 数字行
                new() { VkCode = 0xC0, X = 0, Y = 1.2, Label = "`" },
                new() { VkCode = 0x31, X = 1, Y = 1.2, Label = "1" },
                new() { VkCode = 0x32, X = 2, Y = 1.2, Label = "2" },
                new() { VkCode = 0x33, X = 3, Y = 1.2, Label = "3" },
                new() { VkCode = 0x34, X = 4, Y = 1.2, Label = "4" },
                new() { VkCode = 0x35, X = 5, Y = 1.2, Label = "5" },
                new() { VkCode = 0x36, X = 6, Y = 1.2, Label = "6" },
                new() { VkCode = 0x37, X = 7, Y = 1.2, Label = "7" },
                new() { VkCode = 0x38, X = 8, Y = 1.2, Label = "8" },
                new() { VkCode = 0x39, X = 9, Y = 1.2, Label = "9" },
                new() { VkCode = 0x30, X = 10, Y = 1.2, Label = "0" },
                new() { VkCode = 0xBD, X = 11, Y = 1.2, Label = "-" },
                new() { VkCode = 0xBB, X = 12, Y = 1.2, Label = "=" },
                new() { VkCode = 0x08, X = 13, Y = 1.2, Width = 2, Label = "Bksp" },
                new() { VkCode = 0x2D, X = 15.5, Y = 1.2, Label = "Ins" },
                new() { VkCode = 0x24, X = 16.5, Y = 1.2, Label = "Home" },
                new() { VkCode = 0x21, X = 17.5, Y = 1.2, Label = "PgUp" },
                new() { VkCode = 0x90, X = 19, Y = 1.2, Label = "Num" },
                new() { VkCode = 0x6F, X = 20, Y = 1.2, Label = "/" },
                new() { VkCode = 0x6A, X = 21, Y = 1.2, Label = "*" },
                new() { VkCode = 0x6D, X = 22, Y = 1.2, Label = "-" },

                // QWERTY 行
                new() { VkCode = 0x09, X = 0, Y = 2.2, Width = 1.5, Label = "Tab" },
                new() { VkCode = 0x51, X = 1.5, Y = 2.2, Label = "Q" },
                new() { VkCode = 0x57, X = 2.5, Y = 2.2, Label = "W" },
                new() { VkCode = 0x45, X = 3.5, Y = 2.2, Label = "E" },
                new() { VkCode = 0x52, X = 4.5, Y = 2.2, Label = "R" },
                new() { VkCode = 0x54, X = 5.5, Y = 2.2, Label = "T" },
                new() { VkCode = 0x59, X = 6.5, Y = 2.2, Label = "Y" },
                new() { VkCode = 0x55, X = 7.5, Y = 2.2, Label = "U" },
                new() { VkCode = 0x49, X = 8.5, Y = 2.2, Label = "I" },
                new() { VkCode = 0x4F, X = 9.5, Y = 2.2, Label = "O" },
                new() { VkCode = 0x50, X = 10.5, Y = 2.2, Label = "P" },
                new() { VkCode = 0xDB, X = 11.5, Y = 2.2, Label = "[" },
                new() { VkCode = 0xDD, X = 12.5, Y = 2.2, Label = "]" },
                new() { VkCode = 0xDC, X = 13.5, Y = 2.2, Width = 1.5, Label = "\\" },
                new() { VkCode = 0x2E, X = 15.5, Y = 2.2, Label = "Del" },
                new() { VkCode = 0x23, X = 16.5, Y = 2.2, Label = "End" },
                new() { VkCode = 0x22, X = 17.5, Y = 2.2, Label = "PgDn" },
                new() { VkCode = 0x67, X = 19, Y = 2.2, Label = "7" },
                new() { VkCode = 0x68, X = 20, Y = 2.2, Label = "8" },
                new() { VkCode = 0x69, X = 21, Y = 2.2, Label = "9" },
                new() { VkCode = 0x6B, X = 22, Y = 2.2, Height = 2, Label = "+" },

                // ASDF 行
                new() { VkCode = 0x14, X = 0, Y = 3.2, Width = 1.75, Label = "Caps" },
                new() { VkCode = 0x41, X = 1.75, Y = 3.2, Label = "A" },
                new() { VkCode = 0x53, X = 2.75, Y = 3.2, Label = "S" },
                new() { VkCode = 0x44, X = 3.75, Y = 3.2, Label = "D" },
                new() { VkCode = 0x46, X = 4.75, Y = 3.2, Label = "F" },
                new() { VkCode = 0x47, X = 5.75, Y = 3.2, Label = "G" },
                new() { VkCode = 0x48, X = 6.75, Y = 3.2, Label = "H" },
                new() { VkCode = 0x4A, X = 7.75, Y = 3.2, Label = "J" },
                new() { VkCode = 0x4B, X = 8.75, Y = 3.2, Label = "K" },
                new() { VkCode = 0x4C, X = 9.75, Y = 3.2, Label = "L" },
                new() { VkCode = 0xBA, X = 10.75, Y = 3.2, Label = ";" },
                new() { VkCode = 0xDE, X = 11.75, Y = 3.2, Label = "'" },
                new() { VkCode = 0x0D, X = 12.75, Y = 3.2, Width = 2.25, Label = "Enter" },
                new() { VkCode = 0x64, X = 19, Y = 3.2, Label = "4" },
                new() { VkCode = 0x65, X = 20, Y = 3.2, Label = "5" },
                new() { VkCode = 0x66, X = 21, Y = 3.2, Label = "6" },

                // ZXCV 行
                new() { VkCode = 0xA0, X = 0, Y = 4.2, Width = 2.25, Label = "Shift" },
                new() { VkCode = 0x5A, X = 2.25, Y = 4.2, Label = "Z" },
                new() { VkCode = 0x58, X = 3.25, Y = 4.2, Label = "X" },
                new() { VkCode = 0x43, X = 4.25, Y = 4.2, Label = "C" },
                new() { VkCode = 0x56, X = 5.25, Y = 4.2, Label = "V" },
                new() { VkCode = 0x42, X = 6.25, Y = 4.2, Label = "B" },
                new() { VkCode = 0x4E, X = 7.25, Y = 4.2, Label = "N" },
                new() { VkCode = 0x4D, X = 8.25, Y = 4.2, Label = "M" },
                new() { VkCode = 0xBC, X = 9.25, Y = 4.2, Label = "," },
                new() { VkCode = 0xBE, X = 10.25, Y = 4.2, Label = "." },
                new() { VkCode = 0xBF, X = 11.25, Y = 4.2, Label = "/" },
                new() { VkCode = 0xA1, X = 12.25, Y = 4.2, Width = 2.75, Label = "Shift" },
                new() { VkCode = 0x26, X = 16.5, Y = 4.2, Label = "↑" },
                new() { VkCode = 0x61, X = 19, Y = 4.2, Label = "1" },
                new() { VkCode = 0x62, X = 20, Y = 4.2, Label = "2" },
                new() { VkCode = 0x63, X = 21, Y = 4.2, Label = "3" },
                new() { VkCode = 0x0D, X = 22, Y = 4.2, Height = 2, Label = "Enter" },

                // 底行
                new() { VkCode = 0xA2, X = 0, Y = 5.2, Width = 1.25, Label = "Ctrl" },
                new() { VkCode = 0x5B, X = 1.25, Y = 5.2, Width = 1.25, Label = "Win" },
                new() { VkCode = 0xA4, X = 2.5, Y = 5.2, Width = 1.25, Label = "Alt" },
                new() { VkCode = 0x20, X = 3.75, Y = 5.2, Width = 6.25, Label = "Space" },
                new() { VkCode = 0xA5, X = 10, Y = 5.2, Width = 1.25, Label = "Alt" },
                new() { VkCode = 0x5C, X = 11.25, Y = 5.2, Width = 1.25, Label = "Win" },
                new() { VkCode = 0x5D, X = 12.5, Y = 5.2, Width = 1.25, Label = "Menu" },
                new() { VkCode = 0xA3, X = 13.75, Y = 5.2, Width = 1.25, Label = "Ctrl" },
                new() { VkCode = 0x25, X = 15.5, Y = 5.2, Label = "←" },
                new() { VkCode = 0x28, X = 16.5, Y = 5.2, Label = "↓" },
                new() { VkCode = 0x27, X = 17.5, Y = 5.2, Label = "→" },
                new() { VkCode = 0x60, X = 19, Y = 5.2, Width = 2, Label = "0" },
                new() { VkCode = 0x6E, X = 21, Y = 5.2, Label = "." },
            };

            return new KeyboardLayout
            {
                Name = "104 ANSI",
                Keys = keys,
                TotalWidth = 23,
                TotalHeight = 6.5
            };
        }
    }
}
