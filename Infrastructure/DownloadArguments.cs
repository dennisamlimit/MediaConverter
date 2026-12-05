using System.IO;
using MediaConverter.Models;

namespace MediaConverter.Infrastructure
{
    internal sealed class DownloadArguments
    {
        public string Build(DownloadOptions options, string directory, string tools)
        {
            string template = options.GroupByPlaylist && options.Playlist != PlaylistMode.Single
                ? "%(playlist_title,channel,uploader|Einzeldownloads)s/%(playlist_index|0)s - %(title)s [%(id)s].%(ext)s"
                : "%(title)s [%(id)s].%(ext)s";
            string args = "--ignore-config --newline --no-colors --windows-filenames --trim-filenames 150 --no-overwrites --no-mtime";
            args += " --ffmpeg-location " + CommandLine.Q(tools);
            args += " --js-runtimes " + CommandLine.Q("deno:" + Path.Combine(tools, "deno.exe"));
            args += " --progress-template " + CommandLine.Q("download:MC_PROGRESS:%(progress._percent_str)s | %(progress._speed_str)s | ETA %(progress._eta_str)s");
            args += " -P " + CommandLine.Q(directory) + " -o " + CommandLine.Q(template);
            args += options.Playlist == PlaylistMode.Single ? " --no-playlist" : " --yes-playlist";
            if (options.Playlist == PlaylistMode.Range)
                args += " --playlist-items " + CommandLine.Q(options.PlaylistRange);
            if (options.SkipDuplicates)
                args += " --download-archive " + CommandLine.Q(Path.Combine(directory, ".archive.txt"));
            if (options.IsAudio)
            {
                args += " -x --audio-format " + (options.Format == "ogg" ? "vorbis" : options.Format);
                args += " --audio-quality " + new[] { "0", "320K", "192K", "128K" }[options.QualityIndex];
            }
            else
            {
                string cap = options.QualityIndex == 0 ? "" : "[height<=" + options.QualityLabel.TrimEnd('p') + "]";
                args += " -f " + CommandLine.Q("bv*" + cap + "+ba/b" + cap);
                args += " --merge-output-format " + options.Format + " --recode-video " + options.Format;
            }
            return args + " --embed-metadata";
        }
    }
}
