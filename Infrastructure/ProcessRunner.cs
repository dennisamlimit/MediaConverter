using System;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using MediaConverter.UI;

namespace MediaConverter.Infrastructure
{
    internal sealed class ProcessRunner
    {
        private readonly ConsoleUi ui;
        private Process active;
        private volatile bool cancelled;
        private readonly object Gate = new object();
        public bool Cancelled { get { return cancelled; } }
        public ProcessRunner(ConsoleUi ui) { this.ui = ui; }
        public void Reset() { cancelled = false; }
        public void Cancel()
        {
            cancelled = true;
            lock (Gate)
            {
                try
                {
                    if (active != null && !active.HasExited)
                        using (var kill = Process.Start(new ProcessStartInfo("taskkill.exe", "/PID " + active.Id + " /T /F") { UseShellExecute = false, CreateNoWindow = true })) { }
                }
                catch (InvalidOperationException) { }
                catch (System.ComponentModel.Win32Exception) { }
            }
        }

        public int Run(string exe, string args)
        {
            string tool = System.IO.Path.GetFileNameWithoutExtension(exe);
            ui.Status(tool == "ffmpeg" ? "Konvertierung läuft" : tool == "spotdl" ? "Spotify-Download läuft" : "Download läuft");
            using (var p = new Process { StartInfo = new ProcessStartInfo(exe, args) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 } })
            {
                DataReceivedEventHandler handler = (s, e) => { if (e.Data == null) return; lock (Gate) { if (e.Data.StartsWith("MC_PROGRESS:")) { var m = Regex.Match(e.Data, @"([0-9.]+)%"); double v; if (m.Success && double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) ui.Bar(v, e.Data.Substring(12).Trim()); } else { Console.WriteLine(); ui.Say(e.Data, e.Data.StartsWith("ERROR") ? ConsoleColor.Red : ConsoleColor.DarkGray); } } };
                p.OutputDataReceived += handler; p.ErrorDataReceived += handler;
                p.StartInfo.EnvironmentVariables["PATH"] = System.IO.Path.GetDirectoryName(exe) + ";" + Environment.GetEnvironmentVariable("PATH");
                lock (Gate) { p.Start(); active = p; }
                try { p.BeginOutputReadLine(); p.BeginErrorReadLine(); p.WaitForExit(); int code = p.ExitCode; Console.WriteLine(); ui.Say(cancelled ? "Abgebrochen." : code == 0 ? "Fertig!" : "Nicht vollständig erfolgreich. Details stehen oben.", code == 0 ? ConsoleColor.Green : ConsoleColor.Yellow); ui.Status(cancelled ? "Abgebrochen" : code == 0 ? "Fertig" : "Fehler"); return code; }
                finally { lock (Gate) active = null; }
            }
        }
    }
}
