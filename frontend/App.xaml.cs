using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using CourtCaseSystem.Frontend.Views;

namespace CourtCaseSystem.Frontend
{
    public partial class App : Application
    {
        private Process? _backendProcess;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _ = EnsureBackendAndShowAsync();
        }

        private async Task EnsureBackendAndShowAsync()
        {
            var splash = new SplashWindow();
            splash.Show();

            if (!IsPortOpen("127.0.0.1", 5062))
            {
                StartSqlExpress();
                StartBackendProcess();

                // انتظار فتح منفذ 5062 بحد أقصى 20 ثانية أثناء عرض شاشة البداية
                for (int i = 0; i < 40; i++)
                {
                    if (IsPortOpen("127.0.0.1", 5062)) break;
                    await Task.Delay(500);
                }
            }
        }

        private static bool IsPortOpen(string host, int port)
        {
            try
            {
                using var client = new TcpClient();
                var result = client.BeginConnect(host, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(300));
                if (success) client.EndConnect(result);
                return success;
            }
            catch
            {
                return false;
            }
        }

        private static void StartSqlExpress()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "net",
                    Arguments = "start MSSQL$SQLEXPRESS",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            catch { }
        }

        private void StartBackendProcess()
        {
            string? backendCsproj = FindBackendProject();
            if (backendCsproj == null) return;

            try
            {
                _backendProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "dotnet",
                        Arguments = $"run --project \"{backendCsproj}\" --no-build --no-launch-profile --urls \"http://localhost:5062;https://localhost:7022\"",
                        WorkingDirectory = Path.GetDirectoryName(backendCsproj),
                        CreateNoWindow = true,
                        UseShellExecute = false
                    }
                };
                _backendProcess.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تشغيل الخادم تلقائياً:\n" + ex.Message, "خطأ تشغيل الخادم", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string? FindBackendProject()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "backend", "CourtCase.API", "CourtCase.API.csproj");
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return null;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                if (_backendProcess != null && !_backendProcess.HasExited)
                {
                    _backendProcess.Kill(entireProcessTree: true);
                }
            }
            catch { }
            base.OnExit(e);
        }
    }
}