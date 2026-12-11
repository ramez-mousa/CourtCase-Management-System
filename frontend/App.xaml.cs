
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

            try
            {
                splash.UpdateStatus("جاري التحقق من اتصال الخادم...");

                if (!IsPortOpen("127.0.0.1", 5062))
                {
                    splash.UpdateStatus("جاري تشغيل قاعدة البيانات...");

                    StartSqlExpress();

                    await Task.Delay(2000);

                    splash.UpdateStatus("جاري تشغيل خادم النظام...");

                    StartBackendProcess();

                    bool ready = false;

                    for (int i = 0; i < 60; i++)
                    {
                        if (IsPortOpen("127.0.0.1", 5062))
                        {
                            ready = true;
                            break;
                        }

                        await Task.Delay(500);
                    }

                    if (!ready)
                    {
                        throw new Exception(
                            "لم يستجب الخادم خلال 30 ثانية. " +
                            "تأكد من تشغيل SQL Server ووجود Backend.");
                    }
                }

                splash.UpdateStatus("تم الاتصال بالخادم، جاري فتح النظام...");

                await Task.Delay(500);

                splash.OpenLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "تعذر تشغيل النظام",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                splash.Close();
                Shutdown();
            }
        }

        private static bool IsPortOpen(string host, int port)
        {
            try
            {
                using var client = new TcpClient();

                var result = client.BeginConnect(
                    host, port, null, null);

                bool success = result.AsyncWaitHandle.WaitOne(
                    TimeSpan.FromMilliseconds(300));

                if (success)
                    client.EndConnect(result);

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
            catch
            {
                // سيتم إظهار خطأ إذا لم يصبح الخادم جاهزاً
            }
        }

        private void StartBackendProcess()
        {
            string? backendCsproj = FindBackendProject();

            if (backendCsproj == null)
            {
                throw new FileNotFoundException(
                    "لم يتم العثور على مشروع CourtCase.API.csproj");
            }

            _backendProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments =
                        $"run --project \"{backendCsproj}\" " +
                        "--no-launch-profile " +
                        "--urls \"http://localhost:5062;https://localhost:7022\"",

                    WorkingDirectory =
                        Path.GetDirectoryName(backendCsproj)!,

                    CreateNoWindow = true,
                    UseShellExecute = false
                }
            };

            if (!_backendProcess.Start())
            {
                throw new Exception("فشل بدء تشغيل Backend.");
            }
        }

        private static string? FindBackendProject()
        {
            var dir = new DirectoryInfo(
                AppDomain.CurrentDomain.BaseDirectory);

            while (dir != null)
            {
                string candidate = Path.Combine(
                    dir.FullName,
                    "backend",
                    "CourtCase.API",
                    "CourtCase.API.csproj");

                if (File.Exists(candidate))
                    return candidate;

                dir = dir.Parent;
            }

            return null;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                if (_backendProcess != null &&
                    !_backendProcess.HasExited)
                {
                    _backendProcess.Kill(
                        entireProcessTree: true);
                }
            }
            catch
            {
            }

            base.OnExit(e);
        }
    }
}
