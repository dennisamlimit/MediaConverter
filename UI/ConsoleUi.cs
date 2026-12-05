using System;
using System.IO;
using System.Linq;
using MediaConverter.Models;

namespace MediaConverter.UI
{
    internal sealed class ConsoleUi
    {
        public Theme Theme { get; set; } = new Theme();
        public bool Rgb { get; } = TerminalColors.Enable();
        private string section = "Dashboard";
        private const string Reset = "\u001b[0m";
        private int Width { get { return Math.Max(1, Console.WindowWidth - 1); } }
        private int PanelWidth { get { return Math.Min(68, Width); } }
        public void Status(string status = null)
        {
            string title = "MediaConverter Studio | " + section;
            if (!string.IsNullOrWhiteSpace(status)) title += " | " + status;
            try { Console.Title = title; } catch (IOException) { }
        }
        private void Paint(string text, string fg, string bg = null, ConsoleColor fallback = ConsoleColor.Gray)
        {
            if (Rgb) Console.Write(MediaConverter.Models.Theme.Escape(fg) + (bg == null ? "" : MediaConverter.Models.Theme.Escape(bg, true)) + text + Reset);
            else { Console.ForegroundColor = fallback; if (bg != null) Console.BackgroundColor = ConsoleColor.DarkBlue; Console.Write(text); Console.ResetColor(); }
        }
        private string Color(ConsoleColor c)
        {
            return c == ConsoleColor.Red ? "FB7185" : c == ConsoleColor.Green ? "86EFAC" : c == ConsoleColor.Yellow ? "FBBF24" : c == ConsoleColor.DarkGray ? Theme.Muted : c == ConsoleColor.Cyan || c == ConsoleColor.DarkCyan ? Theme.Accent : Theme.Text;
        }
        public void Say(string s, ConsoleColor c = ConsoleColor.Gray)
        {
            Paint(s, Color(c), null, c == ConsoleColor.Cyan || c == ConsoleColor.DarkCyan ? ConsoleColor.Blue : c); Console.WriteLine();
        }
        private void At(int row, string text, string color, string background = null, bool centered = false)
        {
            int width = PanelWidth;
            if (row < 0 || row >= Console.WindowHeight) return;
            text = text.Substring(0, Math.Min(width, text.Length));
            int left = centered ? (Width - text.Length) / 2 : (Width - width) / 2;
            Console.SetCursorPosition(Math.Max(0, left), Console.WindowTop + row);
            Paint(background == null ? text : text.PadRight(width), color, background, ConsoleColor.White);
        }
        public void Header(string name)
        {
            section = name.Replace(" / ", " · "); Status(); Console.Clear();
            At(1, "MediaConverter Studio", Theme.Accent, centered: true);
            At(2, section, Theme.Muted, centered: true);
            Console.SetCursorPosition(0, Math.Min(4, Console.BufferHeight - 1));
        }
        public int Menu(string title, params string[] entries)
        {
            if (entries.Length == 0) return -1;
            int selected = 0;
            bool old = Console.CursorVisible;
            Status("Auswahl");
            try
            {
                Console.CursorVisible = false;
                while (true)
                {
                    Console.Clear();
                    int height = Console.WindowHeight;
                    int count = Math.Min(entries.Length, Math.Max(1, height - 8));
                    int start = Math.Max(0, Math.Min(selected - count / 2, entries.Length - count));
                    int top = Math.Max(0, (height - count - 7) / 2);
                    At(top, "MediaConverter Studio", Theme.Accent, centered: true);
                    At(top + 1, section, Theme.Muted, centered: true);
                    At(top + 3, title, Theme.Text, centered: true);
                    for (int i = start; i < start + count; i++)
                    {
                        string line = "  " + (i == selected ? "›  " : "   ") + entries[i];
                        At(top + 5 + i - start, line, i == selected ? Theme.SelectedText : Theme.Text, i == selected ? Theme.Selection : null);
                    }
                    At(top + 5 + count, entries.Length > count ? (selected + 1) + " von " + entries.Length : "", Theme.Muted, centered: true);
                    At(top + 6 + count, "↑ ↓  Auswahl     Enter  Weiter     Esc  Zurück", Theme.Muted, centered: true);
                    var input = Console.ReadKey(true); var key = input.Key;
                    if (input.KeyChar >= '1' && input.KeyChar <= '9' && input.KeyChar - '1' < entries.Length) selected = input.KeyChar - '1';
                    if (key == ConsoleKey.Enter) return selected;
                    if (key == ConsoleKey.Escape) return -1;
                    if (key == ConsoleKey.UpArrow) selected = (selected + entries.Length - 1) % entries.Length;
                    if (key == ConsoleKey.DownArrow) selected = (selected + 1) % entries.Length;
                    if (key == ConsoleKey.Home) selected = 0;
                    if (key == ConsoleKey.End) selected = entries.Length - 1;
                }
            }
            finally { Console.ResetColor(); Console.CursorVisible = old; Header(section); }
        }
        public bool Confirm(string text) { return Menu(text, "Nein, zurück", "Ja, weiter") == 1; }
        public void Pause() { Status("Warte auf Eingabe"); Say("\nEnter zum Fortfahren", ConsoleColor.DarkGray); Console.ReadLine(); }
        public void Bar(double percent, string detail)
        {
            int fill = percent < 0 ? 0 : (int)(Math.Max(0, Math.Min(100, percent)) / 5);
            string value = percent < 0 ? "..." : percent.ToString("0.0") + "%";
            string text = "  " + new string('█', fill) + new string('░', 20-fill) + "  " + value + "  " + detail;
            Status("Läuft " + value);
            int width = Width; Console.Write("\r"); Paint(text.Substring(0, Math.Min(width, text.Length)).PadRight(width), Theme.Progress, null, ConsoleColor.Blue);
        }
        public void Preview() { Say("So sieht dein Theme aus.", ConsoleColor.Cyan); Say("Normaler Text", ConsoleColor.Gray); Say("Details", ConsoleColor.DarkGray); Paint("  ›  Aktive Auswahl                  ", Theme.SelectedText, Theme.Selection, ConsoleColor.White); Console.WriteLine(); Bar(65, "Vorschau"); Console.WriteLine(); }
    }
}
