using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class LawyerDashboardWindow : Window
    {
        private readonly List<dynamic> _demoCases = new()
        {
            new { CaseNumber = "CASE-2026-001", Title = "‰“«⁄ ⁄ﬁœ  Ê—Ìœ  Ã«—Ì", Category = "ﬁ÷«Ì« „œ‰Ì… Ê Ã«—Ì…", Status = "SubmittedToCourt" },
            new { CaseNumber = "CASE-2026-002", Title = "ÿ⁄‰ »ﬁ—«— ≈œ«—Ì", Category = "ﬁ÷«Ì« ≈œ«—Ì…", Status = "UnderReview" }
        };

        public LawyerDashboardWindow()
        {
            InitializeComponent();
            DgLawyerCases.ItemsSource = _demoCases;
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì….");
                return;
            }

            string category = (CmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Ã‰«Ì« ";
            _demoCases.Add(new
            {
                CaseNumber = $"CASE-2026-00{_demoCases.Count + 1}",
                Title = TxtTitle.Text.Trim(),
                Category = category,
                Status = "SubmittedToCourt"
            });

            DgLawyerCases.ItemsSource = null;
            DgLawyerCases.ItemsSource = _demoCases;
            TxtTitle.Clear();
            TxtDescription.Clear();
            MessageBox.Show(" „ ≈‰‘«¡ «·ﬁ÷Ì… Ê Ê·Ìœ „·Œ’Â« »‰Ã«Õ (»Ì«‰«   Ã—Ì»Ì…).");
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("«· ⁄œÌ· „ «Õ ··ﬁ÷«Ì« «· Ì Õ«· Â« SubmittedToCourt ›ﬁÿ.");
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}