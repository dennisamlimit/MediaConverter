using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using MediaConverter.Models;
using MediaConverter.Infrastructure;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class GifService
    {
        private readonly ImageConversionService images;
        private readonly ConsoleUi ui;
        public GifService(ImageConversionService images, ConsoleUi ui) { this.images = images; this.ui = ui; }
        public bool Create(IEnumerable<GifFrame> frames, string output, int fps, int width, int height, bool loop)
        {
            string work = Path.Combine(Path.GetTempPath(), "MediaConverter-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(work);
            try
            {
                var ordered = frames.OrderBy(f => f.Number).ToArray();
                string filter = "scale=" + width + ":" + height + ":force_original_aspect_ratio=decrease,pad=" + width + ":" + height + ":(ow-iw)/2:(oh-ih)/2:color=black,setsar=1,format=rgba";
                for (int i = 0; i < ordered.Length; i++)
                {
                    if (images.Cancelled) return false;
                    ui.Bar(100.0 * i / ordered.Length, "Frame " + (i + 1) + "/" + ordered.Length); Console.WriteLine();
                    if (images.Execute("-i " + CommandLine.Q(ordered[i].Path) + " -map 0:v:0 -frames:v 1 -vf " + CommandLine.Q(filter), Path.Combine(work, (i+1).ToString("D6") + ".png")) != 0) return false;
                }
                string input = "-framerate " + fps + " -start_number 1 -i " + CommandLine.Q(Path.Combine(work, "%06d.png"));
                string palette = Path.Combine(work, "palette.png");
                if (images.Execute(input + " -vf palettegen -frames:v 1", palette) != 0 || images.Cancelled) return false;
                return images.Execute(input + " -i " + CommandLine.Q(palette) + " -lavfi paletteuse=dither=sierra2_4a -loop " + (loop ? "0" : "-1"), output) == 0;
            }
            finally { Directory.Delete(work, true); }
        }
    }
}
