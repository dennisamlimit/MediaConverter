using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MediaConverter.Infrastructure;
using MediaConverter.Models;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class ConversionService
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly DependencyService dependencies;
        private readonly ProcessRunner runner;
        private readonly HistoryService history;
        private string Output { get { return settings.Output; } }
        private string Tools { get { return settings.Tools; } }
        public ConversionService(ConsoleUi ui, SettingsService settings, DependencyService dependencies, ProcessRunner runner, HistoryService history)
        { this.ui = ui; this.settings = settings; this.dependencies = dependencies; this.runner = runner; this.history = history; }

        public void Local()
        {
            ui.Header("Lokale Datei"); if (!dependencies.Setup(false, true)) return;
            var sources = new FileInput(ui).Read("Audio & Video konvertieren", false); if (sources.Length == 0) return; string source = sources[0];
            var formats = MediaFormats.Audio.Concat(MediaFormats.Video).ToArray(); int n = ui.Menu("Zielformat", formats); if (n < 0) return; string f = formats[n];
            string dir = Path.Combine(Output, f.ToUpperInvariant()); Directory.CreateDirectory(dir); string dest = Path.Combine(dir, Path.GetFileNameWithoutExtension(source) + "." + f);
            if (File.Exists(dest)) { ui.Say("Die Zieldatei gibt es schon.", ConsoleColor.Yellow); ui.Pause(); return; }
            if (!ui.Confirm("Konvertierung starten?")) return;
            runner.Reset(); string codec = f == "mp3" ? " -c:a libmp3lame -q:a 0" : f == "opus" ? " -c:a libopus" : f == "ogg" ? " -c:a libvorbis" : "";
            int code = runner.Run(dependencies.Exe("ffmpeg"), "-hide_banner -n -i " + CommandLine.Q(source) + (MediaFormats.Audio.Contains(f) ? " -vn" : "") + codec + " " + CommandLine.Q(dest)); history.Log(source, f, code); ui.Pause();
        }
    }
}
