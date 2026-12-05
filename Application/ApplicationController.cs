using System;
using System.Diagnostics;
using System.IO;
using MediaConverter.Infrastructure;
using MediaConverter.Models;
using MediaConverter.Services;
using MediaConverter.UI;
using MediaConverter.Services.Downloaders;

namespace MediaConverter.Application
{
    internal sealed class ApplicationController
    {

        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly DependencyService dependencies;
        private readonly HistoryService history;
        private readonly DownloadService downloads;
        private readonly ConversionService conversion;
        private readonly SpotifyDownloader spotify;
        private readonly ThemeEditor themes;
        private readonly ImageDialog images;
        private readonly MyInstantsDownloader sounds;

        public ApplicationController(ConsoleUi ui, SettingsService settings, DependencyService dependencies, HistoryService history, DownloadService downloads, ConversionService conversion, SpotifyDownloader spotify, ThemeEditor themes, ImageDialog images, MyInstantsDownloader sounds)
        {
            this.ui = ui;
            this.settings = settings;
            this.dependencies = dependencies;
            this.history = history;
            this.downloads = downloads;
            this.conversion = conversion;
            this.spotify = spotify; this.themes = themes; this.images = images; this.sounds = sounds;
        }

        public void Run()
        {
            while (true)
            {
                try
                {
                    ui.Header("Dashboard");
                    int choice = ui.Menu("" + (dependencies.Ready() ? "Tools bereit" : "Setup offen"), "01  Downloads", "02  Audio & Video konvertieren", "03  Bilder konvertieren", "04  GIF Studio", "05  Sounds & Soundbuttons", "06  Bibliothek", "07  Einstellungen", "08  Beenden");
                    switch (choice)
                    {
                        case 0: DownloadMenu(); break;
                        case 1: conversion.Local(); break;
                        case 2: images.Convert(); break;
                        case 3: images.Gif(); break;
                        case 4: SoundMenu(); break;
                        case 5: LibraryMenu(); break;
                        case 6: SettingsMenu(); break;
                        default: return;
                    }
                }
                catch (Exception ex) { ui.Say("Das hat nicht geklappt: " + ex.Message, ConsoleColor.Red); ui.Pause(); }
            }
        }

        private void DownloadMenu()
        {
            ui.Header("Downloads");
            int n = ui.Menu("Was möchtest du laden?", "Audio herunterladen", "Video herunterladen", "Playlists & mehrere Links", "Spotify", "Zurück");
            if (n >= 0 && n <= 2) downloads.Download((DownloadMode)n);
            if (n == 3) spotify.Run();
        }
        private void SoundMenu()
        {
            ui.Header("Sounds");
            int n = ui.Menu("Was brauchst du?", "Myinstants", "Audio herunterladen", "Audio konvertieren", "Zurück");
            if (n == 0) sounds.Run();
            if (n == 1) downloads.Download(DownloadMode.Audio);
            if (n == 2) conversion.Local();
        }
        private void LibraryMenu()
        {
            ui.Header("Bibliothek");
            int n = ui.Menu("Deine Medien", "Output öffnen", "Download-Verlauf", "Zurück");
            if (n == 0) { Directory.CreateDirectory(settings.Output); Process.Start("explorer.exe", CommandLine.Q(settings.Output)); }
            if (n == 1) history.History();
        }
        private void SettingsMenu()
        {
            while (true) {
                ui.Header("Einstellungen");
                int n = ui.Menu("Einstellungen", "Speicherort ändern", "Themes & Farben", "Tools verwalten", "Zurück");
                if (n == 0) settings.ChooseFolder();
                else if (n == 1) themes.Run();
                else if (n == 2) dependencies.Manage();
                else return;
            }
        }
    }
}
