using System;
using System.Windows;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ApiClient _api = new();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TxtError.Visibility = Visibility.Collapsed;
                string code = TxtUserCode.Text.Trim();
                string pass = PwdPassword.Password;

                if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(pass))
                {
                    TxtError.Text = "يرجى إدخال اسم المستخدم وكلمة المرور.";
                    TxtError.Visibility = Visibility.Visible;
                    return;
                }

                var session = await _api.LoginAsync(code, pass);
                if (session == null)
                {
                    TxtError.Text = "بيانات الدخول غير صحيحة. استخدم 101-SY-LW أو JDG-01 أو JDG-02.";
                    TxtError.Visibility = Visibility.Visible;
                    return;
                }

                CurrentSession.CurrentUser = session;
                Window next = session.Role switch
                {
                    UserRole.Lawyer => new LawyerDashboardWindow(),
                    UserRole.GeneralJudge => new GeneralJudgeWindow(),
                    _ => new CommitteeWindow()
                };
                next.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في النظام");
            }
        }
    }
}