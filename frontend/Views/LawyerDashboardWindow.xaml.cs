using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class LawyerDashboardWindow : Window
    {
        private readonly ApiClient _api = new();
        private CaseFileDto? _selectedCase;

        public LawyerDashboardWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadCasesAsync();
        }

        private async System.Threading.Tasks.Task LoadCasesAsync()
        {
            int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;
            var cases = await _api.GetLawyerCasesAsync(lawyerId);
            DgLawyerCases.ItemsSource = cases;

            TxtStatTotal.Text = cases.Count.ToString();
            TxtStatDraft.Text = cases.Count(c => c.Status == CaseStatus.Draft).ToString();
            TxtStatActive.Text = cases.Count(c => c.Status == CaseStatus.SubmittedToCourt || c.Status == CaseStatus.UnderReview).ToString();
            TxtStatClosed.Text = cases.Count(c => c.Status == CaseStatus.Closed).ToString();
        }

        private int GetSelectedCategoryId()
        {
            if (CmbCategory.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int val))
                return val;
            return 1;
        }

        private async void DgLawyerCases_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var brief = DgLawyerCases.SelectedItem as CaseFileDto;
            if (brief == null) return;

            var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
            _selectedCase = full;

            TxtTitle.Text = full.Title;
            TxtDescription.Text = full.Description;
            CmbCategory.SelectedIndex = Math.Clamp(full.CategoryId - 1, 0, 3);
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(submitImmediately: true);
        private async void BtnSaveDraft_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(submitImmediately: false);

        private async System.Threading.Tasks.Task SubmitNewCaseAsync(bool submitImmediately)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì… Ê ›«’Ì·Â« ﬂ«„·….");
                return;
            }

            var created = await _api.CreateCaseAsync(new CreateCaseRequest
            {
                LawyerId = CurrentSession.CurrentUser?.UserId ?? 1,
                CategoryId = GetSelectedCategoryId(),
                Title = TxtTitle.Text.Trim(),
                Description = TxtDescription.Text.Trim(),
                SubmitImmediately = submitImmediately
            });

            if (created != null)
            {
                await LoadCasesAsync();
                TxtTitle.Clear();
                TxtDescription.Clear();
                _selectedCase = null;
                MessageBox.Show(submitImmediately ? " „ ≈‰‘«¡ «·ﬁ÷Ì… Ê≈—”«·Â« ··„Õﬂ„… »‰Ã«Õ." : " „ Õ›Ÿ «·ﬁ÷Ì… ﬂ„”Êœ… »‰Ã«Õ.");
            }
            else
            {
                MessageBox.Show(" ⁄–— Õ›Ÿ «·ﬁ÷Ì… ›Ì «·”Ì—›—.");
            }
        }

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show("Ì—ÃÏ «Œ Ì«— ﬁ÷Ì… „‰ «·ÃœÊ· √Ê·« · ⁄œÌ·Â«.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì… Ê ›«’Ì·Â«.");
                return;
            }

            bool ok = await _api.UpdateCaseAsync(_selectedCase.CaseId, new UpdateCaseRequest
            {
                LawyerId = CurrentSession.CurrentUser?.UserId ?? 1,
                CategoryId = GetSelectedCategoryId(),
                Title = TxtTitle.Text.Trim(),
                Description = TxtDescription.Text.Trim(),
                SubmitForReview = true
            });

            if (!ok)
            {
                MessageBox.Show("·« Ì„ﬂ‰  ⁄œÌ· ﬁ÷Ì…  „ «⁄ „«œÂ« √Ê ≈€·«ﬁÂ«.");
                return;
            }

            await LoadCasesAsync();
            MessageBox.Show(" „  ÕœÌÀ »Ì«‰«  «·ﬁ÷Ì… Ê≈—”«·Â« »‰Ã«Õ.");
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}