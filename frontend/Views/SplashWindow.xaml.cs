
using System.Windows;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
        }

        public void UpdateStatus(string message)
        {
            TxtLoadingStatus.Text = message;
        }

        public void OpenLogin()
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
