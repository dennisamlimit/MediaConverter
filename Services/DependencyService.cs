using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using MediaConverter.Infrastructure;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class DependencyService
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly ProcessRunner runner;
        private string Tools { get { return settings.Tools; } }
        public DependencyService(ConsoleUi ui, SettingsService settings, ProcessRunner runner)
        { this.ui = ui; this.settings = settings; this.runner = runner; }

        public string Exe(string name) { return Path.Combine(Tools, name + ".exe"); }

        public bool Ready() { return new[] { "yt-dlp", "ffmpeg", "ffprobe", "deno" }.All(n => File.Exists(Exe(n))); }

        public void Manage()
        {
            ui.Header("Tools verwalten");
            ui.Say("yt-dlp   | Holt Medien von unterstützten Webseiten.");
            ui.Say("FFmpeg   | Wandelt Audio und Video in dein Wunschformat um.");
            ui.Say("FFprobe  | Liest technische Infos aus Mediendateien.");
            ui.Say("Deno     | JavaScript-Laufzeit für YouTube.");
            int n = ui.Menu("Setup", "Fehlende Tools installieren", "Alle Tools aktualisieren", "Tool-Ordner öffnen", "spotDL installieren / aktualisieren", "Zurück");
            if (n == 0 || n == 1) Setup(n == 1);
            if (n == 3) SetupSpotify(true);
            if (n == 2) Process.Start("explorer.exe", CommandLine.Q(Tools));
        }

        public bool Setup(bool update = false, bool local = false)
        {
            runner.Reset();
            if (!local && (update || !File.Exists(Exe("yt-dlp"))))
            {
                if (!ui.Confirm("yt-dlp herunterladen? Wird für Webseiten und Playlists gebraucht.")) return false;
                Fetch("https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe", "yt-dlp.exe", false);
            }
            if (update || !File.Exists(Exe("ffmpeg")) || !File.Exists(Exe("ffprobe")))
            {
                if (!ui.Confirm("FFmpeg + FFprobe herunterladen? Für Konvertierung und Medieninfos.")) return false;
                Fetch("https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip", "ffmpeg.zip", true, "ffmpeg.exe", "ffprobe.exe");
            }
            if (!local && (update || !File.Exists(Exe("deno"))))
            {
                if (!ui.Confirm("Deno herunterladen? Hilft yt-dlp bei YouTube.")) return false;
                Fetch("https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip", "deno.zip", true, "deno.exe");
            }
            return local ? File.Exists(Exe("ffmpeg")) : Ready();
        }

        public bool SetupSpotify(bool update = false)
        {
            if (!update && File.Exists(Exe("spotdl"))) return true;
            if (!ui.Confirm("spotDL herunterladen? Liest Spotify-Listen und sucht passende Audioquellen.")) return false;
            runner.Reset();
            string url;
            using (var client = new WebClient())
            {
                client.Headers[HttpRequestHeader.UserAgent] = "MediaConverter/2.0";
                string json = client.DownloadString("https://api.github.com/repos/spotDL/spotify-downloader/releases/tags/v4.5.2");
                var matches = System.Text.RegularExpressions.Regex.Matches(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]+)\"");
                url = matches.Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value).FirstOrDefault(v => v.StartsWith("https://github.com/spotDL/spotify-downloader/releases/download/", StringComparison.OrdinalIgnoreCase) && v.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && v.IndexOf("arm", StringComparison.OrdinalIgnoreCase) < 0);
            }
            if (url == null) { ui.Say("Keine Windows-EXE gefunden.", ConsoleColor.Yellow); ui.Pause(); return false; }
            Fetch(url, "spotdl.exe", false);
            return File.Exists(Exe("spotdl"));
        }

        private void Fetch(string url, string name, bool zip, params string[] files)
        {
            string tmp = Path.Combine(Tools, name + ".part");
            ui.Status(name + " wird heruntergeladen");
            ui.Say("Quelle: " + url, ConsoleColor.DarkGray);
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url); req.UserAgent = "MediaConverter/1.0"; req.Timeout = 30000; req.ReadWriteTimeout = 30000;
                using (var res = req.GetResponse()) using (var input = res.GetResponseStream()) using (var output = File.Create(tmp))
                {
                    byte[] buffer = new byte[65536]; long count = 0; int read; var watch = Stopwatch.StartNew();
                    while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (runner.Cancelled) throw new OperationCanceledException("Download abgebrochen.");
                        output.Write(buffer, 0, read); count += read;
                        if (watch.ElapsedMilliseconds >= 100) { ui.Bar(res.ContentLength > 0 ? 100.0 * count / res.ContentLength : -1, (count / 1048576.0).ToString("F1") + " MB"); watch.Restart(); }
                    }
                }
                ui.Bar(100, name); Console.WriteLine();
                if (zip)
                {
                    using (var archive = ZipFile.OpenRead(tmp))
                    {
                        foreach (var file in files)
                        {
                            var entry = archive.Entries.FirstOrDefault(e => string.Equals(e.Name, file, StringComparison.OrdinalIgnoreCase));
                            if (entry == null) throw new IOException(file + " fehlt im Archiv.");
                            string dest = Path.Combine(Tools, file); entry.ExtractToFile(dest + ".new", true); Replace(dest + ".new", dest);
                        }
                    }
                }
                else Replace(tmp, Path.Combine(Tools, name));
                ui.Say("Installiert: " + name, ConsoleColor.Green);
            }
            finally { if (File.Exists(tmp)) File.Delete(tmp); }
        }

        private void Replace(string src, string dest) { if (File.Exists(dest)) File.Replace(src, dest, null); else File.Move(src, dest); }
    }
}
