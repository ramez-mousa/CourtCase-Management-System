using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace CourtCase.Launcher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LauncherForm());
    }
}

internal sealed class LauncherForm : Form
{
    private const string SqlServiceName = "MSSQL$SQLEXPRESS";
    private const string ApiHealthUrl = "https://localhost:7022/api/Committee/judges";
    private const string ApiUrls = "http://localhost:5062;https://localhost:7022";

    private readonly Label _status = new();
    private readonly RichTextBox _output = new();
    private readonly Button _openLogs = new();
    private readonly string _distDirectory = AppContext.BaseDirectory;
    private readonly string _logDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CourtCaseSystem", "Logs");
    private readonly string _logFile;
    private readonly object _logLock = new();
    private Process? _apiProcess;
    private bool _started;

    public LauncherForm()
    {
        Directory.CreateDirectory(_logDirectory);
        _logFile = Path.Combine(_logDirectory, $"launcher-{DateTime.Now:yyyy-MM-dd}.log");

        Text = "CourtCase — مشغّل النظام";
        Width = 690;
        Height = 430;
        MinimumSize = new System.Drawing.Size(560, 330);
        StartPosition = FormStartPosition.CenterScreen;
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Font = new System.Drawing.Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 3,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        _status.Dock = DockStyle.Fill;
        _status.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _status.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        _status.Text = "جارٍ تجهيز مشغّل CourtCase...";

        _output.Dock = DockStyle.Fill;
        _output.ReadOnly = true;
        _output.BackColor = System.Drawing.SystemColors.Window;
        _output.RightToLeft = RightToLeft.Yes;
        _output.Font = new System.Drawing.Font("Consolas", 9F);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            RightToLeft = RightToLeft.Yes,
            WrapContents = false,
        };
        _openLogs.Text = "فتح مجلد السجلات";
        _openLogs.AutoSize = true;
        _openLogs.Click += (_, _) => OpenLogs();
        var close = new Button { Text = "إغلاق", AutoSize = true };
        close.Click += (_, _) => Close();
        buttons.Controls.Add(_openLogs);
        buttons.Controls.Add(close);

        layout.Controls.Add(_status, 0, 0);
        layout.Controls.Add(_output, 0, 1);
        layout.Controls.Add(buttons, 0, 2);
        Controls.Add(layout);

        Shown += async (_, _) =>
        {
            if (_started) return;
            _started = true;
            await LaunchAsync();
        };
    }

    private async Task LaunchAsync()
    {
        try
        {
            var apiPath = Path.Combine(_distDirectory, "CourtCase.API.exe");
            var frontendPath = Path.Combine(_distDirectory, "CourtCaseSystem.Frontend.exe");

            if (!File.Exists(apiPath))
                throw new FileNotFoundException("ملف CourtCase.API.exe غير موجود داخل مجلد dist.", apiPath);
            if (!File.Exists(frontendPath))
                throw new FileNotFoundException("ملف CourtCaseSystem.Frontend.exe غير موجود داخل مجلد dist.", frontendPath);

            SetStatus("1/3 — التحقق من SQL Server...");
            Log("بدء تشغيل CourtCase Launcher.");
            Log($"مجلد التشغيل: {_distDirectory}");
            await EnsureSqlServerRunningAsync();

            SetStatus("2/3 — التحقق من خادم API...");
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
            {
                Timeout = TimeSpan.FromSeconds(4)
            };

            if (await IsApiReadyAsync(http))
            {
                Log("وجدت API يعمل مسبقاً على HTTPS؛ سيتم استخدامه دون تشغيل نسخة ثانية.");
            }
            else
            {
                if (await IsPortListeningAsync(5062) || await IsPortListeningAsync(7022))
                {
                    throw new InvalidOperationException(
                        "المنفذ 5062 أو 7022 مستخدم، لكن API لم يجتز فحص HTTPS. " +
                        "لن أوقف عملية مجهولة تلقائياً. افحص شهادة localhost أو أغلق نسخة CourtCase API القديمة.");
                }

                Log("تشغيل CourtCase.API.exe مع المنفذين 5062 و7022.");
                var startInfo = new ProcessStartInfo
                {
                    FileName = apiPath,
                    WorkingDirectory = _distDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                };
                startInfo.ArgumentList.Add("--urls");
                startInfo.ArgumentList.Add(ApiUrls);

                _apiProcess = Process.Start(startInfo)
                    ?? throw new InvalidOperationException("تعذر إنشاء عملية CourtCase.API.exe.");

                _apiProcess.OutputDataReceived += (_, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data)) Log("[API] " + e.Data);
                };
                _apiProcess.ErrorDataReceived += (_, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data)) Log("[API ERROR] " + e.Data);
                };
                _apiProcess.BeginOutputReadLine();
                _apiProcess.BeginErrorReadLine();

                await WaitForApiReadyAsync(http, _apiProcess, TimeSpan.FromSeconds(75));
            }

            SetStatus("3/3 — تشغيل واجهة النظام...");
            Log("تم التأكد من جاهزية API. تشغيل واجهة WPF.");
            var frontend = Process.Start(new ProcessStartInfo
            {
                FileName = frontendPath,
                WorkingDirectory = _distDirectory,
                UseShellExecute = true,
            });
            if (frontend is null)
                throw new InvalidOperationException("تعذر تشغيل CourtCaseSystem.Frontend.exe.");

            SetStatus("تم تشغيل النظام بنجاح. يمكنك إغلاق هذه النافذة.");
            Log($"تم تشغيل Frontend. PID={frontend.Id}.");
            Log("إغلاق نافذة المشغّل لن يوقف API.");
        }
        catch (Exception ex)
        {
            SetStatus("تعذر تشغيل النظام — راجع التفاصيل والسجل.");
            Log("فشل تشغيل النظام: " + ex);
            MessageBox.Show(
                this,
                ex.Message + Environment.NewLine + Environment.NewLine +
                "تم حفظ التفاصيل في:" + Environment.NewLine + _logFile,
                "CourtCase Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async Task EnsureSqlServerRunningAsync()
    {
        var state = await QuerySqlServiceAsync();
        if (state.Contains("RUNNING", StringComparison.OrdinalIgnoreCase))
        {
            Log("خدمة SQL Server Express تعمل بالفعل.");
            return;
        }

        Log("خدمة SQL Server Express متوقفة؛ سيطلب Windows صلاحية تشغيلها إذا لزم الأمر.");
        var scPath = Path.Combine(Environment.SystemDirectory, "sc.exe");
        var startInfo = new ProcessStartInfo
        {
            FileName = scPath,
            Arguments = $"start \"{SqlServiceName}\"",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Hidden,
        };

        using (var start = Process.Start(startInfo))
        {
            if (start is null)
                throw new InvalidOperationException("لم يتمكن Windows من طلب تشغيل خدمة SQL Server.");
            await start.WaitForExitAsync();
        }

        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline)
        {
            state = await QuerySqlServiceAsync();
            if (state.Contains("RUNNING", StringComparison.OrdinalIgnoreCase))
            {
                Log("تم تشغيل خدمة SQL Server Express.");
                return;
            }
            await Task.Delay(1000);
        }

        throw new InvalidOperationException(
            "لم تصبح خدمة MSSQL$SQLEXPRESS في حالة RUNNING. تحقق من تثبيت SQL Express وصلاحيات Windows.");
    }

    private static async Task<string> QuerySqlServiceAsync()
    {
        var scPath = Path.Combine(Environment.SystemDirectory, "sc.exe");
        var info = new ProcessStartInfo
        {
            FileName = scPath,
            Arguments = $"query \"{SqlServiceName}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        using var process = Process.Start(info)
            ?? throw new InvalidOperationException("تعذر فحص حالة خدمة SQL Server.");
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return (await stdoutTask) + Environment.NewLine + (await stderrTask);
    }

    private async Task<bool> IsApiReadyAsync(HttpClient http)
    {
        try
        {
            using var response = await http.GetAsync(ApiHealthUrl);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Log("فحص API الحالي لم ينجح: " + ex.Message);
            return false;
        }
    }

    private async Task WaitForApiReadyAsync(HttpClient http, Process apiProcess, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        string lastError = "لم تصل استجابة ناجحة بعد.";

        while (DateTime.UtcNow < deadline)
        {
            if (apiProcess.HasExited)
            {
                throw new InvalidOperationException(
                    $"توقف CourtCase.API.exe أثناء بدء التشغيل. ExitCode={apiProcess.ExitCode}. راجع سجل API.");
            }

            try
            {
                using var response = await http.GetAsync(ApiHealthUrl);
                if (response.IsSuccessStatusCode)
                {
                    Log($"API جاهز: HTTP {(int)response.StatusCode}.");
                    return;
                }
                lastError = $"API أعاد HTTP {(int)response.StatusCode} ({response.StatusCode}).";
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
            }

            await Task.Delay(1000);
        }

        throw new TimeoutException(
            "لم يصبح API جاهزاً خلال 75 ثانية. آخر سبب: " + lastError + Environment.NewLine +
            "تحقق من ثقة شهادة HTTPS localhost، ومن اتصال SQL Server.");
    }

    private static async Task<bool> IsPortListeningAsync(int port)
    {
        foreach (var address in new[] { IPAddress.Loopback, IPAddress.IPv6Loopback })
        {
            try
            {
                using var client = new TcpClient(address.AddressFamily);
                await client.ConnectAsync(address, port).WaitAsync(TimeSpan.FromMilliseconds(350));
                return true;
            }
            catch
            {
                // A failed loopback connection means no listener was found on this address.
            }
        }
        return false;
    }

    private void SetStatus(string value)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => SetStatus(value)));
            return;
        }
        _status.Text = value;
    }

    private void Log(string message)
    {
        var line = $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] {message}";
        lock (_logLock)
        {
            File.AppendAllText(_logFile, line + Environment.NewLine, new UTF8Encoding(false));
        }

        if (IsDisposed || !IsHandleCreated) return;
        try
        {
            if (InvokeRequired)
                BeginInvoke(new Action(() => AppendLine(line)));
            else
                AppendLine(line);
        }
        catch (InvalidOperationException)
        {
            // The window may be closing while the API writes to its log stream.
        }
    }

    private void AppendLine(string line)
    {
        if (_output.IsDisposed) return;
        _output.AppendText(line + Environment.NewLine);
        _output.SelectionStart = _output.TextLength;
        _output.ScrollToCaret();
    }

    private void OpenLogs()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = _logDirectory,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "فتح السجلات", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
