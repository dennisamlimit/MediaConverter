using System.Collections.Generic;

namespace MediaConverter.Models
{
    internal enum DownloadMode { Audio, Video, Multiple }
    internal enum PlaylistMode { Single, All, Range }

    internal sealed class DownloadOptions
    {
        public bool IsAudio { get; set; }
        public string Format { get; set; }
        public int QualityIndex { get; set; }
        public string QualityLabel { get; set; }
        public PlaylistMode Playlist { get; set; }
        public string PlaylistRange { get; set; }
        public bool GroupByPlaylist { get; set; }
        public bool SkipDuplicates { get; set; }
        public List<string> Urls { get; } = new List<string>();
    }
}
