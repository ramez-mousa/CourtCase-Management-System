using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class GeneralJudgeWindow : Window
    {
        private readonly ApiClient _api = new();

        private List<CaseFileDto> _cases = new();
        private List<JudgeDto> _recommendedJudges = new();

        private CaseFileDto? _selectedCase;

        public GeneralJudgeWindow()
        {
            InitializeComponent();

            BindJudgeIdentity();

            Loaded += async (_, _) => await LoadDataAsync();
        }

        private void BindJudgeIdentity()
        {
            var user = CurrentSession.CurrentUser;

            string code = string.IsNullOrWhiteSpace(user?.UserCode)
                ? "JDG-01"
                : user.UserCode.Trim();

            TxtJudgeFullName.Text = string.IsNullOrWhiteSpace(user?.FullName)
                ? code
                : user.FullName.Trim();

            TxtJudgeCode.Text = code;
        }

        private async Task LoadDataAsync()
        {
            _cases = await _api.GetSubmittedCasesAsync();

            DgSubmittedCases.ItemsSource = _cases;

            TxtPendingCasesCount.Text = _cases.Count.ToString(
                CultureInfo.InvariantCulture
            );

            await LoadAvailableLawyersAsync();
        }

        private int? GetLawyerTypeFilter()
        {
            return CmbLawyerTypeFilter.SelectedItem is ComboBoxItem item
                   && int.TryParse(item.Tag?.ToString(), out int value)
                   && value > 0
                ? value
                : null;
        }

        private async Task LoadAvailableLawyersAsync()
        {
            CmbAvailableLawyers.ItemsSource =
                await _api.GetAvailableLawyersAsync(GetLawyerTypeFilter());
        }

        private async void CmbLawyerTypeFilter_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                await LoadAvailableLawyersAsync();
            }
        }

        private async void DgSubmittedCases_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (DgSubmittedCases.SelectedItem is not CaseFileDto selectedCase)
            {
                return;
            }

            _selectedCase = selectedCase;

            TxtSelectedCaseTitle.Text =
                $"{selectedCase.CaseNumber} - {selectedCase.Title} ({selectedCase.DisplayCategory})";

            _recommendedJudges =
                await _api.GetRecommendedJudgesAsync(selectedCase.CategoryId);

            DgRecommendedJudges.ItemsSource = _recommendedJudges;
        }

        private async void BtnApproveAssign_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show(
                    "يرجى اختيار قضية أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            var selectedIds = _recommendedJudges
                .Where(judge => judge.IsSelected)
                .Select(judge => judge.JudgeId)
                .ToList();

            if (selectedIds.Count == 0)
            {
                MessageBox.Show(
                    "يرجى تحديد قاضٍ واحد على الأقل لتشكيل اللجنة.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            bool ok = await _api.AssignCommitteeAsync(
                _selectedCase.CaseId,
                new ApproveAndAssignCommitteeRequest
                {
                    GeneralJudgeId = CurrentSession.CurrentUser?.UserId ?? 1,
                    JudgeIds = selectedIds
                }
            );

            MessageBox.Show(
                ok
                    ? "تم اعتماد القضية وتشكيل اللجنة بنجاح."
                    : "تعذر اعتماد القضية وتشكيل اللجنة.",
                ok ? "تمت العملية بنجاح" : "خطأ",
                MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Error
            );

            if (ok)
            {
                await LoadDataAsync();
            }
        }

        private async void BtnAppointLawyer_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show(
                    "يرجى اختيار قضية أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (CmbAvailableLawyers.SelectedValue is not int lawyerId
                || lawyerId <= 0)
            {
                MessageBox.Show(
                    "يرجى اختيار محامٍ أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            bool ok = await _api.AppointLawyerAsync(
                _selectedCase.CaseId,
                new AppointLawyerRequestDto
                {
                    JudgeId = CurrentSession.CurrentUser?.UserId ?? 1,
                    LawyerId = lawyerId
                }
            );

            MessageBox.Show(
                ok
                    ? "تم تعيين المحامي للقضية بنجاح."
                    : "تعذر تعيين المحامي للقضية.",
                ok ? "تمت العملية بنجاح" : "خطأ",
                MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Error
            );
        }

        private async void BtnRefresh_Click(
            object sender,
            RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private void BtnLogout_Click(
            object sender,
            RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;

            new LoginWindow().Show();

            Close();
        }
    }
}