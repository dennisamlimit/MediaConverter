using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using MediaConverter.Infrastructure;
using MediaConverter.UI;

namespace MediaConverter.Services.Downloaders
{
    internal sealed class MyInstantsDownloader
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly ProcessRunner runner;
        private readonly HistoryService history;
        public MyInstantsDownloader(ConsoleUi ui, SettingsService settings, ProcessRunner runner, HistoryService history)
        { this.ui = ui; this.settings = settings; this.runner = runner; this.history = history; }

        private static bool Valid(Uri uri)
        { return uri.Scheme == "https" && (uri.Host == "www.myinstants.com" || uri.Host == "myinstants.com"); }

        internal static Uri Resolve(Uri page, string html)
        {
            foreach (Match match in Regex.Matches(WebUtility.HtmlDecode(html), "[\"']((?:https://(?:www\\.)?myinstants\\.com)?/media/sounds/[^\"'<>]+?\\.mp3(?:\\?[^\"'<>]*)?)[\"']", RegexOptions.IgnoreCase))
            {
                Uri audio;
                if (Uri.TryCreate(page, match.Groups[1].Value, out audio) && Valid(audio)) return audio;
            }
            throw new InvalidDataException("Kein MP3-Link gefunden. Schau, ob der Sound noch online ist.");
        }

        public void Run()
        {
            ui.Header("Sounds / Myinstants");
            ui.Say("Füge Sound-Links von myinstants.com ein. Leer = zurück.");
            runner.Reset();
            while (!runner.Cancelled)
            {
                Console.Write("  > "); string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) return;
                Uri page;
                if (!Uri.TryCreate(input.Trim(), UriKind.Absolute, out page) || !Valid(page) || (!page.AbsolutePath.Contains("/instant/") && !page.AbsolutePath.StartsWith("/media/sounds/")))
                { ui.Say("Bitte einen gültigen Myinstants-Link (HTTPS) eingeben.", ConsoleColor.Yellow); continue; }
                string temp = null;
                try
                {
                    Uri audio = page;
                    if (!page.AbsolutePath.StartsWith("/media/sounds/"))
                    {
                        using (var client = new WebClient()) { client.Headers[HttpRequestHeader.UserAgent] = "MediaConverter/1.0"; audio = Resolve(page, client.DownloadString(page)); }
                    }
                    string dir = Path.Combine(settings.Output, "MP3", "Sounds", "Myinstants"); Directory.CreateDirectory(dir);
                    string name = Uri.UnescapeDataString(Path.GetFileNameWithoutExtension(audio.AbsolutePath));
                    foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
                    name = name.Trim(' ', '.'); if (name.Length == 0) name = "Sound";
                    string dest = Path.Combine(dir, name + ".mp3");
                    if (File.Exists(dest)) { ui.Say("Schon vorhanden: " + dest, ConsoleColor.Yellow); continue; }
                    temp = dest + "." + Guid.NewGuid().ToString("N") + ".part";
                    var request = (HttpWebRequest)WebRequest.Create(audio); request.UserAgent = "MediaConverter/1.0"; request.Timeout = 30000; request.ReadWriteTimeout = 30000; request.AllowAutoRedirect = false;
                    using (var response = (HttpWebResponse)request.GetResponse())
                    using (var stream = response.GetResponseStream())
                    using (var output = File.Create(temp))
                    {
                        if (response.StatusCode != HttpStatusCode.OK) throw new IOException("Sound nicht verfügbar.");
                        byte[] buffer = new byte[16384]; long total = 0; int read;
                        while (!runner.Cancelled && (read = stream.Read(buffer, 0, buffer.Length)) > 0)
                        { output.Write(buffer, 0, read); total += read; ui.Bar(response.ContentLength > 0 ? total * 100.0 / response.ContentLength : -1, (total / 1024) + " KB"); }
                        if (!runner.Cancelled && (total == 0 || (response.ContentLength > 0 && total != response.ContentLength))) throw new IOException("Download unvollständig.");
                    }
                    Console.WriteLine();
                    if (runner.Cancelled) { history.Log(page.AbsoluteUri, "mp3", 1); return; }
                    File.Move(temp, dest); ui.Status("Download fertig"); history.Log(page.AbsoluteUri, "mp3", 0); ui.Say("Gespeichert: " + dest, ConsoleColor.Green);
                }
                catch (Exception ex) { history.Log(page.AbsoluteUri, "mp3", 1); ui.Say("Hat nicht geklappt: " + ex.Message, ConsoleColor.Red); }
                finally { if (temp != null && File.Exists(temp)) File.Delete(temp); }
            }
        }
    }
}
