using System;
using System.IO;
using System.Windows.Forms;
using MediaConverter.UI;

namespace MediaConverter.Services
{
    internal sealed class SettingsService
    {
        private readonly ConsoleUi ui;
        public string Home { get; private set; }
        public string Tools { get; private set; }
        private string Config { get; set; }
        public string Output { get; private set; }
        public SettingsService(ConsoleUi ui)
        {
            this.ui = ui;
            Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MediaConverter");
            Tools = Path.Combine(Home, "tools");
            Config = Path.Combine(Home, "output.txt");
            Directory.CreateDirectory(Tools);
            Output = File.Exists(Config) ? File.ReadAllText(Config).Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "MediaConverter");
        }

        public void ChooseFolder()
        {
            ui.Header("Speicherort");
            using (var dialog = new FolderBrowserDialog { Description = "Wähle den Ordner für MediaConverter", ShowNewFolderButton = true, SelectedPath = Directory.Exists(Output) ? Output : "" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                Output = string.Equals(Path.GetFileName(dialog.SelectedPath.TrimEnd(Path.DirectorySeparatorChar)), "MediaConverter", StringComparison.OrdinalIgnoreCase) ? dialog.SelectedPath : Path.Combine(dialog.SelectedPath, "MediaConverter");
                Directory.CreateDirectory(Output); File.WriteAllText(Config, Output);
            }
        }
    }
}
