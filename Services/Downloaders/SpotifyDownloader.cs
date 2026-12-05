using System;
using System.IO;
using System.Linq;
using MediaConverter.Infrastructure;
using MediaConverter.UI;
namespace MediaConverter.Services.Downloaders
{
    internal sealed class SpotifyDownloader
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly DependencyService dependencies;
        private readonly ProcessRunner runner;
        private readonly HistoryService history;
        public SpotifyDownloader(ConsoleUi ui, SettingsService settings, DependencyService dependencies, ProcessRunner runner, HistoryService history)
        { this.ui = ui; this.settings = settings; this.dependencies = dependencies; this.runner = runner; this.history = history; }
        public void Run()
        {
            ui.Header("Downloads / Spotify");
            ui.Say("Song-, Album- oder Playlist-Link eingeben. Die Musik kommt aus passenden anderen Quellen.");
            string url = Console.ReadLine(); Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.Scheme != "https" || uri.Host != "open.spotify.com") return;
            string[] formats = { "mp3", "flac", "ogg", "opus", "m4a", "wav" };
            int f = ui.Menu("Wunschformat", formats.Select(x => x.ToUpperInvariant()).ToArray());
            if (f < 0) return;
            int group = ui.Menu("Ordnerstruktur", "Nach Format und Liste", "Nur nach Format");
            if (group < 0 || !ui.Confirm("Spotify-Link verarbeiten?")) return;
            if (!dependencies.Setup(local: true) || !dependencies.SetupSpotify()) return;
            string folder = Path.Combine(settings.Output, formats[f].ToUpperInvariant(), "Spotify");
            Directory.CreateDirectory(folder);
            string template = Path.Combine(folder, group == 0 ? "{list-name}\\{artists} - {title}.{output-ext}" : "{artists} - {title}.{output-ext}");
            string args = "download " + CommandLine.Q(uri.AbsoluteUri) + " --format " + formats[f] + " --output " + CommandLine.Q(template) + " --ffmpeg " + CommandLine.Q(dependencies.Exe("ffmpeg")) + " --overwrite skip";
            runner.Reset(); int code = runner.Run(dependencies.Exe("spotdl"), args); history.Log(url, formats[f], code); ui.Pause();
        }
    }
}
