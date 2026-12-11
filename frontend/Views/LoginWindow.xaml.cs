
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ApiClient _api = new();
        private bool _isLoggingIn;

        public LoginWindow()
        {
            InitializeComponent();

            Loaded += async (_, _) =>
                await CheckServerStatusAsync();

            KeyDown += async (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    await PerformLoginAsync();
                }
            };
        }

        private async Task CheckServerStatusAsync()
        {
            using var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(5)
            };

            string checkUrl =
                ApiClient.ApiBaseUrl.TrimEnd('/') +
                "/api/Committee/judges";

            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    using var response =
                        await client.GetAsync(checkUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        TxtServerStatus.Text = "الخادم متصل";
                        StatusDot.Fill =
                            new SolidColorBrush(
                                Color.FromRgb(16, 185, 129));

                        return;
                    }
                }
                catch
                {
                    // إعادة المحاولة
                }

                await Task.Delay(1000);
            }

            TxtServerStatus.Text = "تعذر الاتصال بالخادم";
            StatusDot.Fill =
                new SolidColorBrush(
                    Color.FromRgb(220, 38, 38));
        }

        private async void BtnLogin_Click(
            object sender,
            RoutedEventArgs e)
        {
            await PerformLoginAsync();
        }

        private async Task PerformLoginAsync()
        {
            if (_isLoggingIn)
                return;

            TxtError.Visibility = Visibility.Collapsed;
            TxtError.Text = string.Empty;

            string code = TxtUserCode.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(code) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowError(
                    "يرجى إدخال رمز المستخدم وكلمة المرور.");

                return;
            }

            try
            {
                _isLoggingIn = true;
                BtnLogin.IsEnabled = false;
                Cursor = Cursors.Wait;

                UserSessionDto? session =
                    await _api.LoginAsync(code, password);

                if (session == null)
                {
                    ShowError(
                        "لم يتم تسجيل الدخول. " +
                        "لم يستلم التطبيق جلسة مستخدم من الخادم.");

                    return;
                }

                if (session.UserId <= 0)
                {
                    ShowError(
                        $"معرف المستخدم غير صالح. " +
                        $"القيمة المستلمة: {session.UserId}");

                    return;
                }

                CurrentSession.CurrentUser = session;

                Window nextWindow;

                switch (session.Role)
                {
                    case UserRole.Lawyer:
                        nextWindow = new LawyerDashboardWindow();
                        break;

                    case UserRole.GeneralJudge:
                        nextWindow = new GeneralJudgeWindow();
                        break;

                    case UserRole.CommitteeJudge:
                        nextWindow = new CommitteeWindow();
                        break;

                    default:
                        ShowError(
                            $"دور المستخدم غير معروف. " +
                            $"القيمة المستلمة: {(int)session.Role}");

                        return;
                }

                nextWindow.Show();
                Close();
            }
            catch (HttpRequestException ex)
            {
                ShowError(
                    "تعذر الاتصال بالخادم:\n" + ex.Message);
            }
            catch (TaskCanceledException)
            {
                ShowError(
                    "انتهت مهلة الاتصال بالخادم. " +
                    "تأكد من تشغيل API.");
            }
            catch (Exception ex)
            {
                ShowError(
                    "حدث خطأ أثناء تسجيل الدخول:\n" +
                    ex.Message);
            }
            finally
            {
                _isLoggingIn = false;
                BtnLogin.IsEnabled = true;
                Cursor = Cursors.Arrow;
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
