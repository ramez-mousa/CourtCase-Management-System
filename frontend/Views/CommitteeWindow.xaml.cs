
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class CommitteeWindow : Window
    {
        private readonly ApiClient _api = new();

        private List<CaseFileDto> _cases = new();
        private CaseFileDto? _selectedCase;

        public CommitteeWindow()
        {
            InitializeComponent();

            BindJudgeIdentity();

            TxtNextSessionDate.Text = DateTime.Now
                .AddDays(7)
                .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            Loaded += async (_, _) => await LoadCasesAsync();
        }

        // Bind current judge information
        private void BindJudgeIdentity()
        {
            var user = CurrentSession.CurrentUser;

            string code = string.IsNullOrWhiteSpace(user?.UserCode)
                ? "JDG-02"
                : user.UserCode.Trim();

            TxtCommitteeJudgeName.Text =
                string.IsNullOrWhiteSpace(user?.FullName)
                    ? code
                    : user.FullName.Trim();

            TxtCommitteeJudgeCode.Text = code;
        }

        // Load committee cases
        private async Task LoadCasesAsync()
        {
            int judgeId = CurrentSession.CurrentUser?.UserId ?? 2;

            _cases = await _api.GetCommitteeCasesAsync(judgeId);

            DgCommitteeCases.ItemsSource = _cases;
        }

        // Select a case and load its details
        private async void DgCommitteeCases_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (DgCommitteeCases.SelectedItem is not CaseFileDto c)
                return;

            _selectedCase = await _api.GetCaseDetailsAsync(c.CaseId) ?? c;

            TxtSelectedCommitteeCase.Text =
                $"{_selectedCase.CaseNumber} - {_selectedCase.Title}";

            // Display Western digits
            TxtSessionCounter.Text =
                _selectedCase.CurrentSessionCount.ToString(
                    CultureInfo.InvariantCulture);

            TxtVerdict.Text = _selectedCase.VerdictText ?? string.Empty;

            bool isClosed = _selectedCase.Status == CaseStatus.Closed;

            BtnScheduleNext.IsEnabled = !isClosed;
            BtnSubmitVerdict.IsEnabled = !isClosed;

            TxtCaseLockStatus.Text = isClosed
                ? "هذه القضية مغلقة بعد اعتماد الحكم النهائي، ولا يمكن جدولة جلسات إضافية."
                : "القضية مفتوحة، ويمكن متابعة الجلسات أو إصدار الحكم النهائي.";

            DgSessions.ItemsSource =
                await _api.GetCaseSessionsAsync(_selectedCase.CaseId);
        }

        // Schedule the next session
        private async void BtnScheduleNext_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show(
                    "يرجى اختيار قضية أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (_selectedCase.Status == CaseStatus.Closed)
            {
                MessageBox.Show(
                    "هذه القضية مغلقة بعد صدور الحكم النهائي، ولا يمكن إضافة جلسات جديدة.",
                    "عملية غير مسموحة",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string dateText = TxtNextSessionDate.Text.Trim();

            bool validDate =
                DateTime.TryParse(
                    dateText,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out DateTime nextDt)
                ||
                DateTime.TryParse(dateText, out nextDt);

            if (!validDate)
            {
                MessageBox.Show(
                    "يرجى إدخال موعد الجلسة بالتنسيق الصحيح: YYYY-MM-DD HH:mm",
                    "موعد غير صالح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var resp = await _api.ScheduleNextSessionAsync(
                _selectedCase.CaseId,
                new ScheduleNextSessionRequest
                {
                    JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,

                    CurrentSessionNotes =
                        TxtSessionNotes.Text.Trim(),

                    NextSessionDate = nextDt,

                    IsVerdictSession =
                        ChkIsVerdictSession.IsChecked == true
                });

            if (resp != null)
            {
                string successMessage =
                    string.IsNullOrWhiteSpace(resp.Message)
                        ? $"تمت جدولة الجلسة رقم ({resp.SessionNumber.ToString(CultureInfo.InvariantCulture)}) بنجاح."
                        : resp.Message;

                MessageBox.Show(
                    successMessage,
                    "تمت العملية بنجاح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                TxtSessionNotes.Clear();

                await LoadCasesAsync();

                DgSessions.ItemsSource =
                    await _api.GetCaseSessionsAsync(_selectedCase.CaseId);

                TxtSessionCounter.Text =
                    resp.SessionNumber.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                MessageBox.Show(
                    "تعذر جدولة الجلسة القادمة. يرجى المحاولة مرة أخرى.",
                    "فشل العملية",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Submit final verdict
        private async void BtnSubmitVerdict_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show(
                    "يرجى اختيار قضية أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(TxtVerdict.Text))
            {
                MessageBox.Show(
                    "يرجى إدخال نص الحكم النهائي قبل الاعتماد.",
                    "بيانات ناقصة",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool ok = await _api.SubmitDecisionAsync(
                _selectedCase.CaseId,
                new SubmitFinalDecisionRequest
                {
                    JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,

                    VerdictText = TxtVerdict.Text.Trim()
                });

            MessageBox.Show(
                ok
                    ? "تم اعتماد الحكم النهائي وإغلاق القضية بنجاح."
                    : "تعذر اعتماد الحكم النهائي. يرجى المحاولة مرة أخرى.",

                ok ? "تمت العملية بنجاح" : "فشل العملية",

                MessageBoxButton.OK,

                ok
                    ? MessageBoxImage.Information
                    : MessageBoxImage.Error);

            if (ok)
            {
                await LoadCasesAsync();

                BtnScheduleNext.IsEnabled = false;
                BtnSubmitVerdict.IsEnabled = false;

                TxtCaseLockStatus.Text =
                    "أُغلقت هذه القضية بعد اعتماد الحكم النهائي، ولا يمكن جدولة جلسات إضافية.";
            }
        }

        // Refresh cases
        private async void BtnRefresh_Click(
            object sender,
            RoutedEventArgs e)
        {
            await LoadCasesAsync();
        }

        // Logout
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
