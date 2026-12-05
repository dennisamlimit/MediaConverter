using System;
using System.IO;
using System.Linq;
using MediaConverter.Infrastructure;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class HistoryService
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly ProcessRunner runner;
        private string Home { get { return settings.Home; } }
        public HistoryService(ConsoleUi ui, SettingsService settings, ProcessRunner runner)
        { this.ui = ui; this.settings = settings; this.runner = runner; }

        public void Log(string source, string format, int code) { File.AppendAllText(Path.Combine(Home, "history.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + format + " | " + (runner.Cancelled ? "ABBRUCH" : code == 0 ? "OK" : "FEHLER " + code) + " | " + source + Environment.NewLine); }

        public void History() { ui.Header("Verlauf"); string file = Path.Combine(Home, "history.txt"); if (File.Exists(file)) foreach (string line in File.ReadLines(file).Reverse().Take(30)) ui.Say(line); else ui.Say("Hier ist noch nichts los."); ui.Pause(); }
    }
}
