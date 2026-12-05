using System;
using System.Linq;
using System.Text.RegularExpressions;
using MediaConverter.Models;

namespace MediaConverter.UI
{
    internal sealed class DownloadDialog
    {
        private readonly ConsoleUi ui;
        public DownloadDialog(ConsoleUi ui) { this.ui = ui; }

        public DownloadOptions Read(DownloadMode mode)
        {
            var options = new DownloadOptions { IsAudio = mode == DownloadMode.Audio };
            if (mode == DownloadMode.Multiple)
            {
                int type = ui.Menu("Medientyp", "Audio", "Video");
                if (type < 0) return null;
                options.IsAudio = type == 0;
            }
            var formats = options.IsAudio ? MediaFormats.Audio : MediaFormats.Video;
            int format = ui.Menu("Dateiformat", formats.Select(x => x.ToUpperInvariant()).ToArray());
            if (format < 0) return null;
            options.Format = formats[format];
            string[] qualities = options.IsAudio
                ? new[] { "Beste Qualität", "320 kbit/s", "192 kbit/s", "128 kbit/s" }
                : new[] { "Beste Qualität", "2160p", "1440p", "1080p", "720p", "480p" };
            int quality = ui.Menu("Qualität (abhängig von der Quelle)", qualities);
            if (quality < 0) return null;
            options.QualityIndex = quality;
            options.QualityLabel = qualities[quality];
            int playlist = ui.Menu("Playlist-Modus", "Nur einzelnes Medium", "Ganze Playlist", "Playlist-Bereich auswählen");
            if (playlist < 0) return null;
            options.Playlist = (PlaylistMode)playlist;
            if (options.Playlist == PlaylistMode.Range)
            {
                ui.Say("Einträge (z.B. 1-5,8,10):");
                options.PlaylistRange = Console.ReadLine();
                if (!Regex.IsMatch(options.PlaylistRange ?? "", @"^[0-9,-]+$")) return null;
            }
            ReadUrls(options, mode == DownloadMode.Multiple);
            if (options.Urls.Count == 0) return null;
            int organize = ui.Menu("Ordnerstruktur", "Nach Format und Playlist", "Nur nach Format");
            if (organize < 0) return null;
            options.GroupByPlaylist = organize == 0;
            int duplicates = ui.Menu("Bereits geladene Medien", "Überspringen", "Erneut verarbeiten (vorhandene Dateien behalten)");
            if (duplicates < 0) return null;
            options.SkipDuplicates = duplicates == 0;
            return options;
        }

        private void ReadUrls(DownloadOptions options, bool multiple)
        {
            do
            {
                ui.Say("Link eingeben" + (multiple ? " (leer = fertig)" : "") + ":", ConsoleColor.White);
                string url = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(url)) break;
                Uri uri;
                if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
                {
                    ui.Say("Bitte einen gültigen HTTP(S)-Link eingeben.", ConsoleColor.Yellow);
                    continue;
                }
                options.Urls.Add(uri.AbsoluteUri);
            } while (multiple || options.Urls.Count == 0);
        }
    }
}
