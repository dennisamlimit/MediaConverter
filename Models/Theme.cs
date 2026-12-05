using System;
using System.Globalization;

namespace MediaConverter.Models
{
    internal sealed class Theme
    {
        public string Accent = "93C5FD", Text = "EFF6FF", Muted = "94A3B8", Selection = "1D4ED8", SelectedText = "FFFFFF", Progress = "60A5FA";
        public string[] Values() { return new[] { Accent, Text, Muted, Selection, SelectedText, Progress }; }
        public static Theme From(string[] v)
        {
            if (v.Length != 6) throw new FormatException("Sechs Farben erwartet.");
            foreach (var s in v) { int n; if (s.Length != 6 || !int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out n)) throw new FormatException("Ungültige Farbe."); }
            return new Theme { Accent = v[0], Text = v[1], Muted = v[2], Selection = v[3], SelectedText = v[4], Progress = v[5] };
        }
        public static string Escape(string hex, bool background = false)
        {
            int n = int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return "\u001b[" + (background ? "48" : "38") + ";2;" + (n >> 16) + ";" + ((n >> 8) & 255) + ";" + (n & 255) + "m";
        }
    }
}
