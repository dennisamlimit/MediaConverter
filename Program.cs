using System;
using System.Net;
using System.Text;
using MediaConverter.Application;
using MediaConverter.Infrastructure;
using MediaConverter.Services;
using MediaConverter.UI;
using MediaConverter.Services.Downloaders;

namespace MediaConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "MediaConverter Studio | Startet";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var ui = new ConsoleUi();
            var settings = new SettingsService(ui);
            var runner = new ProcessRunner(ui);
            var dependencies = new DependencyService(ui, settings, runner);
            var history = new HistoryService(ui, settings, runner);
            var downloads = new DownloadService(ui, settings, dependencies, runner, history);
            var files = new FileInput(ui);
            var imageConversion = new ImageConversionService(settings, dependencies, runner);
            var imageDialog = new ImageDialog(ui, files, imageConversion, new GifService(imageConversion, ui));
            var conversion = new ConversionService(ui, settings, dependencies, runner, history);
            ConsoleCancelEventHandler cancel = (sender, args) => { args.Cancel = true; runner.Cancel(); };
            Console.CancelKeyPress += cancel;
            try { new ApplicationController(ui, settings, dependencies, history, downloads, conversion, new SpotifyDownloader(ui, settings, dependencies, runner, history), new ThemeEditor(ui, settings), imageDialog, new MyInstantsDownloader(ui, settings, runner, history)).Run(); }
            finally { Console.CancelKeyPress -= cancel; }
        }
    }
}
