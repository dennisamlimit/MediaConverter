using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using MediaConverter.Models;
using MediaConverter.Services;

namespace MediaConverter.UI
{
    internal sealed class ThemeEditor
    {
        private readonly ConsoleUi ui;
        private readonly string file;
        public ThemeEditor(ConsoleUi ui, SettingsService settings) { this.ui = ui; file = Path.Combine(settings.Home, "theme.txt"); try { if (File.Exists(file)) ui.Theme = Theme.From(File.ReadAllLines(file)); } catch (FormatException) { } catch (IOException) { } }
        public void Run()
        {
            Theme original = ui.Theme;
            try {
                while (true)
                {
                    ui.Header("Settings / Theme Studio");
                    var colors = ui.Theme.Values();
                    int choice = ui.Menu("Theme Studio", "Akzent   #" + colors[0], "Text   #" + colors[1], "Details   #" + colors[2], "Auswahlfläche   #" + colors[3], "Auswahltext   #" + colors[4], "Fortschritt   #" + colors[5], "Preset auswählen", "Vorschau", "Speichern", "Verwerfen / zurück");
                    if (choice < 0 || choice == 9) return;
                    if (choice == 8) { File.WriteAllLines(file, ui.Theme.Values()); original = ui.Theme; return; }
                    if (choice == 7) { ui.Header("Theme / Vorschau"); ui.Preview(); if (!ui.Rgb) ui.Say("Dieses Terminal unterstützt hier kein RGB."); ui.Pause(); continue; }
                    if (choice == 6) {
                        int p = ui.Menu("Presets", "Ice (Standard)", "Amethyst", "Rose Noir", "Ember", "Emerald", "Midnight", "Neon", "Ocean", "Sunset", "Monochrome", "Lavender", "Gold", "Zurück");
                        string[][] presets = { new Theme().Values(), new[]{"A78BFA","E5E7EB","9CA3AF","6D28D9","FFFFFF","F472B6"}, new[]{"F472B6","FCE7F3","A8A29E","9D174D","FFFFFF","FB7185"}, new[]{"FB923C","FFF7ED","A8A29E","9A3412","FFFFFF","FBBF24"}, new[]{"34D399","ECFDF5","94A3B8","065F46","FFFFFF","A3E635"}, new[]{"818CF8","E0E7FF","94A3B8","312E81","FFFFFF","C084FC"}, new[]{"A3E635","F7FEE7","A1A1AA","365314","FFFFFF","22D3EE"}, new[]{"2DD4BF","CCFBF1","94A3B8","115E59","FFFFFF","38BDF8"}, new[]{"FDA4AF","FFF1F2","A8A29E","9F1239","FFFFFF","FDBA74"}, new[]{"E5E7EB","F3F4F6","9CA3AF","374151","FFFFFF","D1D5DB"}, new[]{"DDD6FE","F5F3FF","A1A1AA","5B21B6","FFFFFF","C4B5FD"}, new[]{"FCD34D","FFFBEB","A8A29E","854D0E","FFFFFF","F59E0B"} };
                        if (p >= 0 && p < presets.Length) ui.Theme = Theme.From(presets[p]); continue;
                    }
                    using (var picker = new ColorDialog { FullOpen = true, AnyColor = true, Color = ColorTranslator.FromHtml("#" + colors[choice]) })
                    { if (picker.ShowDialog() == DialogResult.OK) { colors[choice] = picker.Color.R.ToString("X2") + picker.Color.G.ToString("X2") + picker.Color.B.ToString("X2"); ui.Theme = Theme.From(colors); } }
                }
            } finally { ui.Theme = original; }
        }
    }
}
