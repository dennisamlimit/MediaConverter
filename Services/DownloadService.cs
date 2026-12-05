using System;
using System.IO;
using MediaConverter.Infrastructure;
using MediaConverter.Models;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class DownloadService
    {
        private readonly ConsoleUi ui;
        private readonly SettingsService settings;
        private readonly DependencyService dependencies;
        private readonly ProcessRunner runner;
        private readonly HistoryService history;
        private readonly DownloadDialog dialog;
        private readonly DownloadArguments arguments;

        public DownloadService(ConsoleUi ui, SettingsService settings, DependencyService dependencies, ProcessRunner runner, HistoryService history)
        {
            this.ui = ui;
            this.settings = settings;
            this.dependencies = dependencies;
            this.runner = runner;
            this.history = history;
            dialog = new DownloadDialog(ui);
            arguments = new DownloadArguments();
        }

        public void Download(DownloadMode mode)
        {
            ui.Header("Neuer Download");
            if (!dependencies.Ready() && !dependencies.Setup()) return;
            DownloadOptions options = dialog.Read(mode);
            if (options == null) return;
            if (!ui.Confirm("Download starten? " + options.Urls.Count + " Link(s) · " + options.Format.ToUpperInvariant() + " · " + options.QualityLabel)) return;
            Execute(options);
            ui.Pause();
        }

        private void Execute(DownloadOptions options)
        {
            string directory = Path.Combine(settings.Output, options.Format.ToUpperInvariant());
            Directory.CreateDirectory(directory);
            string args = arguments.Build(options, directory, settings.Tools);
            runner.Reset();
            foreach (string url in options.Urls)
            {
                if (runner.Cancelled) break;
                ui.Say("\n" + url, ConsoleColor.DarkCyan);
                int code = runner.Run(dependencies.Exe("yt-dlp"), args + " -- " + CommandLine.Q(url));
                history.Log(url, options.Format, code);
            }
        }
    }
}
