using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using MediaConverter.Models;
using MediaConverter.Services;

namespace MediaConverter.UI
{
    internal sealed class ImageDialog
    {
        private readonly ConsoleUi ui;
        private readonly FileInput files;
        private readonly ImageConversionService images;
        private readonly GifService gifs;
        public ImageDialog(ConsoleUi ui, FileInput files, ImageConversionService images, GifService gifs)
        { this.ui = ui; this.files = files; this.images = images; this.gifs = gifs; }
        public void Convert()
        {
            var sources = files.Read("Bilder konvertieren"); if (sources.Length == 0) return;
            int n = ui.Menu("Zielformat für " + sources.Length + " Bild(er)", ImageFormats.All); if (n < 0) return;
            string format = ImageFormats.All[n];
            if (!ui.Confirm(sources.Length + " Bild(er) als " + format.ToUpperInvariant() + " speichern?") || !images.Prepare()) return;
            int ok = 0;
            foreach (string source in sources)
            {
                if (images.Cancelled) break;
                string dest = images.Destination(Path.GetFileName(source), format);
                ui.Say(Path.GetFileName(source) + " -> " + Path.GetFileName(dest));
                if (images.Convert(source, dest, format) == 0) ok++;
            }
            ui.Say(ok + " von " + sources.Length + " Bildern fertig.", ConsoleColor.Green); ui.Pause();
        }
        public void Gif()
        {
            var frames = new List<GifFrame>();
            Add(frames, files.Read("GIF / Frames hinzufügen")); if (frames.Count == 0) return;
            int fps = 10, width = 480, height = 480; bool loop = true; string name = "Animation.gif";
            while (true)
            {
                ui.Header("GIF Studio");
                int n = ui.Menu(frames.Count + " Frames | " + fps + " FPS | " + width + "x" + height, "Frames bearbeiten / nummerieren", "Weitere Bilder hinzufügen", "Nach Dateinummer sortieren", "FPS: " + fps, "Größe: " + width + " x " + height, "Endlosschleife: " + (loop ? "An" : "Aus"), "Dateiname: " + name, "GIF erstellen", "Zurück");
                if (n < 0 || n == 8) return;
                if (n == 0) Edit(frames);
                if (n == 1) Add(frames, files.Read("Weitere Frames"));
                if (n == 2) { frames = frames.OrderBy(f => NumericName(f.Path)).ThenBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToList(); Renumber(frames); }
                if (n == 3) fps = Number("FPS (1-50)", fps, 1, 50);
                if (n == 4) { width = Number("Breite (16-1920)", width, 16, 1920); height = Number("Höhe (16-1920)", height, 16, 1920); }
                if (n == 5) loop = !loop;
                if (n == 6) { ui.Header("Dateiname"); ui.Say("Name ohne Endung:"); string input = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(input) && input.IndexOfAny(Path.GetInvalidFileNameChars()) < 0) name = Path.GetFileNameWithoutExtension(input.Trim()) + ".gif"; }
                if (n == 7)
                {
                    if (frames.Count < 2) { ui.Say("Mindestens zwei Frames nötig."); ui.Pause(); continue; }
                    if (!ui.Confirm("GIF jetzt erstellen?") || !images.Prepare()) continue;
                    string dest = images.Destination(name, "gif");
                    if (gifs.Create(frames, dest, fps, width, height, loop)) ui.Say("Gespeichert: " + dest, ConsoleColor.Green);
                    else ui.Say("GIF nicht erstellt.", ConsoleColor.Yellow);
                    ui.Pause();
                }
            }
        }
        private void Edit(List<GifFrame> frames)
        {
            while (frames.Count > 0)
            {
                ui.Header("GIF / Frames");
                int n = ui.Menu("Frame auswählen", frames.Select(f => f.Number.ToString("D3") + " | " + Path.GetFileName(f.Path)).Concat(new[] { "Zurück" }).ToArray());
                if (n < 0 || n >= frames.Count) return;
                int action = ui.Menu("Frame " + frames[n].Number, "Neue Frame-Nummer", "Entfernen", "Zurück");
                if (action == 0) { int pos = Number("Neue Position (1-" + frames.Count + ")", n+1, 1, frames.Count); var frame = frames[n]; frames.RemoveAt(n); frames.Insert(pos-1, frame); }
                if (action == 1) frames.RemoveAt(n);
                Renumber(frames);
            }
        }
        private int Number(string label, int current, int min, int max)
        {
            ui.Header(label); ui.Say("Aktuell: " + current + " | Enter = behalten"); int value;
            return int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max ? value : current;
        }
        private static long NumericName(string path) { long n; return long.TryParse(Path.GetFileNameWithoutExtension(path), out n) ? n : long.MaxValue; }
        private static void Renumber(List<GifFrame> frames) { for (int i = 0; i < frames.Count; i++) frames[i].Number = i+1; }
        private static void Add(List<GifFrame> frames, IEnumerable<string> paths) { foreach (string path in paths) frames.Add(new GifFrame(path, frames.Count+1)); }
    }
}
