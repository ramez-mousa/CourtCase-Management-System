using System;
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
            DgLawyerCases.ItemsSource = await _api.GetLawyerCasesAsync(lawyerId);
        }

        private CaseCategory GetSelectedCategory()
        {
            if (CmbCategory.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int val))
                return (CaseCategory)val;
            return CaseCategory.Felonies;
        }

        private void DgLawyerCases_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedCase = DgLawyerCases.SelectedItem as CaseFileDto;
            if (_selectedCase == null) return;

            TxtTitle.Text = _selectedCase.Title;
            TxtDescription.Text = _selectedCase.Description;
            CmbCategory.SelectedIndex = Math.Clamp((int)_selectedCase.Category - 1, 0, 3);
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            await SubmitNewCaseAsync(isDraft: false);
        }

        private async void BtnSaveDraft_Click(object sender, RoutedEventArgs e)
        {
            await SubmitNewCaseAsync(isDraft: true);
        }

        private async System.Threading.Tasks.Task SubmitNewCaseAsync(bool isDraft)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì… Ê ›«’Ì·Â« ﬂ«„·….");
                return;
            }

            var created = await _api.CreateCaseAsync(new CreateCaseRequest
            {
                LawyerId = CurrentSession.CurrentUser?.UserId ?? 1,
                Category = GetSelectedCategory(),
                Title = TxtTitle.Text.Trim(),
                Description = TxtDescription.Text.Trim(),
                IsDraft = isDraft
            });

            if (created != null)
            {
                await LoadCasesAsync();
                TxtTitle.Clear();
                TxtDescription.Clear();
                _selectedCase = null;
                MessageBox.Show(isDraft ? " „ Õ›Ÿ «·ﬁ÷Ì… ﬂ„”Êœ… »‰Ã«Õ." : " „ ≈‰‘«¡ «·ﬁ÷Ì… Ê≈—”«·Â« ··„Õﬂ„… »‰Ã«Õ.");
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
                Category = GetSelectedCategory(),
                Title = TxtTitle.Text.Trim(),
                Description = TxtDescription.Text.Trim(),
                SubmitNow = true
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