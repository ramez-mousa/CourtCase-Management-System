using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class LawyerDashboardWindow : Window
    {
        private readonly ApiClient _api = new();
        private List<CaseFileDto> _allCases = new();
        private CaseFileDto? _selectedCase;
        private bool _isBusy;

        public LawyerDashboardWindow()
        {
            InitializeComponent();
            BindLawyerIdentity();
            Loaded += async (_, _) => await LoadCasesAsync();
        }

        private void BindLawyerIdentity()
        {
            var user = CurrentSession.CurrentUser;
            string code = string.IsNullOrWhiteSpace(user?.UserCode) ? "101-SY-LW" : user.UserCode.Trim();
            string fullName = string.IsNullOrWhiteSpace(user?.FullName) ? code : user.FullName.Trim();

            TxtLawyerFullName.Text = fullName;
            TxtLawyerCode.Text = code;
            TxtLawyerAvatar.Text = fullName.Length > 0 ? fullName[0].ToString() : "„";
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.Wait : Cursors.Arrow;
            IsEnabled = !busy;
        }

        private async Task LoadCasesAsync()
        {
            try
            {
                SetBusy(true);
                int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;
                _allCases = await _api.GetLawyerCasesAsync(lawyerId);
                DgLawyerCases.ItemsSource = _allCases;
                DgTrackingCases.ItemsSource = _allCases;

                TxtStatTotal.Text = _allCases.Count.ToString();
                TxtStatDraft.Text = _allCases.Count(c => c.Status == CaseStatus.Draft).ToString();
                TxtStatActive.Text = _allCases.Count(c => c.Status == CaseStatus.SubmittedToCourt || c.Status == CaseStatus.UnderReview).ToString();
                TxtStatClosed.Text = _allCases.Count(c => c.Status == CaseStatus.Closed).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(" ⁄–—  Õ„Ì· ﬁ«∆„… «·ﬁ÷«Ì« „‰ «·Œ«œ„:\n" + ex.Message, "Œÿ√ « ’«·", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void BtnNavManage_Click(object sender, RoutedEventArgs e)
        {
            if (ViewManageCases.Visibility == Visibility.Visible) return;

            ViewManageCases.Visibility = Visibility.Visible;
            ViewTrackingLog.Visibility = Visibility.Collapsed;

            BtnNavManage.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#194D45"));
            BtnNavManage.Foreground = Brushes.White;
            BtnNavTracking.Background = Brushes.Transparent;
            BtnNavTracking.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B7DFD3"));

            TxtPageHeader.Text = "≈œ«—… «·ﬁ÷«Ì« Ê«·œ⁄«ÊÏ «·ﬁ÷«∆Ì…";
            TxtPageSubHeader.Text = "”Ã¯· œ⁄ÊÏ ÃœÌœ…° «Õ›ŸÂ« ﬂ„”Êœ…° √Ê ⁄œ¯· »Ì«‰«  «·ﬁ÷«Ì« ﬁ»· «⁄ „«œÂ« „‰ «·ﬁ«÷Ì «·⁄«„.";

            if (Resources["ViewTransition"] is Storyboard sb) sb.Begin(this);
        }

        private void BtnNavTracking_Click(object sender, RoutedEventArgs e)
        {
            if (ViewTrackingLog.Visibility == Visibility.Visible) return;

            ViewManageCases.Visibility = Visibility.Collapsed;
            ViewTrackingLog.Visibility = Visibility.Visible;
            DgTrackingCases.ItemsSource = _allCases;

            BtnNavTracking.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#194D45"));
            BtnNavTracking.Foreground = Brushes.White;
            BtnNavManage.Background = Brushes.Transparent;
            BtnNavManage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B7DFD3"));

            TxtPageHeader.Text = "”Ã· «·„ «»⁄… «·ﬁ÷«∆Ì Ê«·√Õﬂ«„";
            TxtPageSubHeader.Text = " «»⁄ Õ«·… ﬁ÷«Ì«ﬂ ·œÏ «·ﬁ«÷Ì «·⁄«„ Ê«··Ã«‰ «·ﬁ÷«∆Ì… Ê«ÿ·⁄ ⁄·Ï „‰ÿÊﬁ «·√Õﬂ«„ «·’«œ—….";

            if (Resources["ViewTransition"] is Storyboard sb) sb.Begin(this);
        }

        private void TxtSearchTracking_TextChanged(object sender, TextChangedEventArgs e)
        {
            string q = TxtSearchTracking.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                DgTrackingCases.ItemsSource = _allCases;
                return;
            }

            DgTrackingCases.ItemsSource = _allCases
                .Where(c => (c.CaseNumber?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)
                         || (c.Title?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        private async void DgTrackingCases_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgTrackingCases.SelectedItem is not CaseFileDto brief) return;

            try
            {
                Cursor = Cursors.Wait;
                var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
                TxtTrackCaseHeader.Text = $"{full.CaseNumber} ó {full.Title}";
                TxtTrackStatus.Text = $"«·„—Õ·… «·Õ«·Ì…: {full.Status}";
                TxtTrackDesc.Text = full.Description;
                TxtTrackVerdict.Text = !string.IsNullOrWhiteSpace(full.VerdictText)
                    ? full.VerdictText
                    : "·„ Ì’œ— Õﬂ„ ‰Â«∆Ì ›Ì Â–Â «·ﬁ÷Ì… »⁄œ (ﬁÌœ «·≈Ã—«¡«  «·ﬁ÷«∆Ì…).";
            }
            finally
            {
                if (!_isBusy) Cursor = Cursors.Arrow;
            }
        }

        private int GetSelectedCategoryId()
        {
            if (CmbCategory.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int val))
                return val;
            return 1;
        }

        private async void DgLawyerCases_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgLawyerCases.SelectedItem is not CaseFileDto brief) return;

            try
            {
                Cursor = Cursors.Wait;
                var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
                _selectedCase = full;

                TxtTitle.Text = full.Title;
                TxtDescription.Text = full.Description;
                CmbCategory.SelectedIndex = Math.Clamp(full.CategoryId - 1, 0, 3);
            }
            catch (Exception ex)
            {
                MessageBox.Show(" ⁄–— Ã·»  ›«’Ì· «·ﬁ÷Ì…:\n" + ex.Message, " ‰»ÌÂ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                if (!_isBusy) Cursor = Cursors.Arrow;
            }
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(submitImmediately: true);
        private async void BtnSaveDraft_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(submitImmediately: false);

        private async Task SubmitNewCaseAsync(bool submitImmediately)
        {
            if (_isBusy) return;

            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì… Ê ›«’Ì·Â« ﬂ«„·….", "»Ì«‰«  ‰«ﬁ’…", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (submitImmediately)
            {
                var confirm = MessageBox.Show(
                    "Â· √‰  „ √ﬂœ „‰ ≈—”«· «·œ⁄ÊÏ —”„Ì« ≈·Ï «·„Õﬂ„…ø\n·‰   „ﬂ‰ „‰  ⁄œÌ·Â« »⁄œ «⁄ „«œÂ« „‰ «·ﬁ«÷Ì «·⁄«„.",
                    " √ﬂÌœ ≈—”«· «·œ⁄ÊÏ",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirm != MessageBoxResult.Yes) return;
            }

            try
            {
                SetBusy(true);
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
                    TxtTitle.Clear();
                    TxtDescription.Clear();
                    _selectedCase = null;
                    await LoadCasesAsync();
                    MessageBox.Show(
                        submitImmediately ? " „ ≈‰‘«¡ «·ﬁ÷Ì… Ê≈—”«·Â« ··„Õﬂ„… »‰Ã«Õ." : " „ Õ›Ÿ «·ﬁ÷Ì… ﬂ„”Êœ… »‰Ã«Õ.",
                        "‰Ã«Õ «·⁄„·Ì…",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(" ⁄–— Õ›Ÿ «·ﬁ÷Ì… ›Ì «·”Ì—›—.", "Œÿ√", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ÕœÀ Œÿ√ √À‰«¡ ≈—”«· «·»Ì«‰« :\n" + ex.Message, "Œÿ√ « ’«·", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;

            if (_selectedCase == null)
            {
                MessageBox.Show("Ì—ÃÏ «Œ Ì«— ﬁ÷Ì… „‰ «·ÃœÊ· √Ê·« · ⁄œÌ·Â«.", " ‰»ÌÂ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· ⁄‰Ê«‰ «·ﬁ÷Ì… Ê ›«’Ì·Â«.", "»Ì«‰«  ‰«ﬁ’…", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                SetBusy(true);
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
                    MessageBox.Show("·« Ì„ﬂ‰  ⁄œÌ· ﬁ÷Ì…  „ «⁄ „«œÂ« √Ê ≈€·«ﬁÂ«.", "€Ì— „”„ÊÕ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                await LoadCasesAsync();
                MessageBox.Show(" „  ÕœÌÀ »Ì«‰«  «·ﬁ÷Ì… Ê≈—”«·Â« »‰Ã«Õ.", "‰Ã«Õ «· ÕœÌÀ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ÕœÀ Œÿ√ √À‰«¡  ÕœÌÀ «·ﬁ÷Ì…:\n" + ex.Message, "Œÿ√ « ’«·", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            new LoginWindow().Show();
            Close();
        }
    }
}