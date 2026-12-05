using System;
using System.IO;
using MediaConverter.Infrastructure;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class ImageConversionService
    {
        private readonly SettingsService settings;
        private readonly DependencyService dependencies;
        private readonly ProcessRunner runner;
        public ImageConversionService(SettingsService settings, DependencyService dependencies, ProcessRunner runner)
        { this.settings = settings; this.dependencies = dependencies; this.runner = runner; }
        public bool Prepare() { return dependencies.Setup(false, true); }
        public bool Cancelled { get { return runner.Cancelled; } }
        public string Destination(string name, string format)
        {
            string folder = Path.Combine(settings.Output, format.ToUpperInvariant()); Directory.CreateDirectory(folder);
            string safe = Path.GetFileNameWithoutExtension(name);
            if (string.IsNullOrWhiteSpace(safe)) safe = "Bild";
            string path = Path.Combine(folder, safe + "." + format);
            int i = 2;
            while (File.Exists(path)) path = Path.Combine(folder, safe + " (" + i++ + ")." + format);
            return path;
        }
        public int Convert(string source, string destination, string format)
        {
            string extra = format == "jpg" ? " -q:v 2" : format == "webp" ? " -c:v libwebp -quality 90" : format == "avif" ? " -c:v libaom-av1 -still-picture 1" : format == "ico" ? " -vf scale=256:256:force_original_aspect_ratio=decrease,pad=256:256:(ow-iw)/2:(oh-ih)/2 -pix_fmt bgra" : "";
            return Execute("-i " + CommandLine.Q(source) + " -map 0:v:0 -frames:v 1" + extra, destination);
        }
        public int Execute(string args, string destination)
        {
            string temp = Path.Combine(Path.GetDirectoryName(destination), ".mc-" + Guid.NewGuid().ToString("N") + Path.GetExtension(destination));
            try
            {
                int result = runner.Run(dependencies.Exe("ffmpeg"), "-hide_banner -loglevel error -nostdin -n " + args + " " + CommandLine.Q(temp));
                if (result == 0 && !runner.Cancelled && File.Exists(temp)) { File.Move(temp, destination); return 0; }
                return result == 0 ? 1 : result;
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
