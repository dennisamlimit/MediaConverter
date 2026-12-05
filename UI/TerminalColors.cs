using System;
using System.Runtime.InteropServices;

namespace MediaConverter.UI
{
    internal static class TerminalColors
    {
        [DllImport("kernel32.dll")] private static extern IntPtr GetStdHandle(int id);
        [DllImport("kernel32.dll")] private static extern bool GetConsoleMode(IntPtr handle, out uint mode);
        [DllImport("kernel32.dll")] private static extern bool SetConsoleMode(IntPtr handle, uint mode);
        public static bool Enable()
        {
            if (Console.IsOutputRedirected) return false;
            try { var h = GetStdHandle(-11); uint mode; return GetConsoleMode(h, out mode) && SetConsoleMode(h, mode | 4); }
            catch { return false; }
        }
    }
}
