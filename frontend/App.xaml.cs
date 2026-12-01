using System;
using System.Linq;
using System.Windows;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Views;

namespace CourtCaseSystem.Frontend
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Any(a => a.Equals("--test", StringComparison.OrdinalIgnoreCase)))
            {
                int exitCode = await FrontendSelfTestRunner.RunAllTestsAsync();
                Shutdown(exitCode);
                return;
            }

            base.OnStartup(e);
            new SplashWindow().Show();
        }
    }
}