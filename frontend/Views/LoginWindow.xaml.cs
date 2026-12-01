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
            Loaded += async (_, _) => await CheckServerStatusAsync();
            KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter) BtnLogin_Click(this, new RoutedEventArgs());
            };
        }

        private async Task CheckServerStatusAsync()
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            string checkUrl = ApiClient.ApiBaseUrl.TrimEnd('/') + "/api/Committee/judges";

            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    var resp = await client.GetAsync(checkUrl);
                    if (resp.IsSuccessStatusCode)
                    {
                        TxtServerStatus.Text = "الخادم متصل";
                        StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
                        return;
                    }
                }
                catch
                {
                }

                await Task.Delay(800);
            }

            TxtServerStatus.Text = "الخادم غير متصل";
            StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94A3B8"));
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoggingIn) return;

            TxtError.Visibility = Visibility.Collapsed;
            TxtError.Text = string.Empty;

            string code = TxtUserCode.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(password))
            {
                TxtError.Text = "يرجى إدخال رمز المستخدم وكلمة المرور.";
                TxtError.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                _isLoggingIn = true;
                BtnLogin.IsEnabled = false;
                Cursor = Cursors.Wait;

                UserSessionDto? session = await _api.LoginAsync(code, password);
                if (session == null)
                {
                    TxtError.Text = "بيانات الدخول غير صحيحة.";
                    TxtError.Visibility = Visibility.Visible;
                    return;
                }

                CurrentSession.CurrentUser = session;

                Window nextWindow = session.Role switch
                {
                    UserRole.Lawyer => new LawyerDashboardWindow(),
                    UserRole.GeneralJudge => new GeneralJudgeWindow(),
                    UserRole.CommitteeJudge => new CommitteeWindow(),
                    _ => new LawyerDashboardWindow()
                };

                nextWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                TxtError.Text = ex.Message;
                TxtError.Visibility = Visibility.Visible;
            }
            finally
            {
                _isLoggingIn = false;
                BtnLogin.IsEnabled = true;
                Cursor = Cursors.Arrow;
            }
        }
    }
}