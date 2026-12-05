using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MediaConverter.UI
{
    internal sealed class FileInput
    {
        private readonly ConsoleUi ui;
        public FileInput(ConsoleUi ui) { this.ui = ui; }
        public string[] Read(string title, bool multiple = true)
        {
            ui.Header(title);
            int mode = ui.Menu("Dateien hinzufügen", "Reinziehen / Pfade einfügen", "Dateien auswählen", "Zurück");
            if (mode == 1)
            {
                using (var dialog = new OpenFileDialog { Multiselect = multiple, Filter = "Alle Dateien|*.*", Title = title })
                    return dialog.ShowDialog() == DialogResult.OK ? dialog.FileNames : new string[0];
            }
            var files = new List<string>();
            if (mode != 0) return files.ToArray();
            ui.Header(title);
            ui.Say("Zieh deine Dateien hier rein und drück Enter.");
            ui.Say("Leere Eingabe = fertig. Mehrere Dateien gehen auch.", ConsoleColor.DarkGray);
            while (true)
            {
                Console.Write("  > "); string line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) break;
                string whole = line.Trim().Trim('"');
                var paths = File.Exists(whole) ? new[] { whole } : Regex.Matches(line, "\"([^\"]+)\"|[^\\s]+ ".TrimEnd()).Cast<Match>().Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Value).ToArray();
                foreach (string path in paths)
                {
                    if (!File.Exists(path)) { ui.Say("Nicht gefunden: " + path, ConsoleColor.Yellow); continue; }
                    string full = Path.GetFullPath(path);
                    if (!files.Contains(full, StringComparer.OrdinalIgnoreCase)) files.Add(full);
                    if (!multiple) return files.ToArray();
                }
                ui.Say(files.Count + " Datei(en) ausgewählt.", ConsoleColor.Green);
            }
            return files.ToArray();
        }
    }
}
