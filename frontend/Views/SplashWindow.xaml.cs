using System.Threading.Tasks;
using System.Windows;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) =>
            {
                await Task.Delay(1100);
                TxtLoadingStatus.Text = "جاري تحميل وحدات المحامين واللجان القضائية...";
                await Task.Delay(1150);
                new LoginWindow().Show();
                Close();
            };
        }
    }
}