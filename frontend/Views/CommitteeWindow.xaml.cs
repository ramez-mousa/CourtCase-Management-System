using System;
using System.Linq;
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
        private CaseFileDto? _selectedCase;

        public CommitteeWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadCasesAsync();
        }

        private async System.Threading.Tasks.Task LoadCasesAsync()
        {
            int judgeId = CurrentSession.CurrentUser?.UserId ?? 2;
            DgAssigned.ItemsSource = await _api.GetCommitteeCasesAsync(judgeId);
        }

        private async void DgAssigned_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var brief = DgAssigned.SelectedItem as CaseFileDto;
            if (brief == null) return;

            var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
            _selectedCase = full;

            TxtCaseDetails.Text = $"{full.CaseNumber} - {full.Title}{Environment.NewLine}{full.Description}";
            TxtDecision.Text = full.VerdictText ?? string.Empty;

            int myId = CurrentSession.CurrentUser?.UserId ?? 2;
            var myMember = full.CommitteeMembers?.FirstOrDefault(m => m.JudgeId == myId);
            TxtNotes.Text = myMember?.Notes ?? string.Empty;
        }

        private async void BtnSaveNotes_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCase == null)
            {
                MessageBox.Show("يرجى تحديد قضية أولاً.");
                return;
            }

            bool ok = await _api.SaveNotesAsync(_selectedCase.CaseId, new SaveJudgeNotesRequest
            {
                JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,
                Notes = TxtNotes.Text.Trim()
            });

            MessageBox.Show(ok ? "تم حفظ الملاحظات بنجاح." : "تعذر حفظ الملاحظات (تأكد أنك عضو في لجنة هذه القضية).");
        }

        private async void BtnSubmitDecision_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCase == null || string.IsNullOrWhiteSpace(TxtDecision.Text))
            {
                MessageBox.Show("يرجى تحديد القضية وكتابة القرار النهائي.");
                return;
            }

            bool ok = await _api.SubmitDecisionAsync(_selectedCase.CaseId, new SubmitFinalDecisionRequest
            {
                JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,
                VerdictText = TxtDecision.Text.Trim()
            });

            if (ok)
            {
                await LoadCasesAsync();
                MessageBox.Show("تم إصدار القرار النهائي وإغلاق القضية.");
            }
            else
            {
                MessageBox.Show("تعذر إصدار الحكم (تأكد أنك عضو في اللجنة وأن القضية قيد النظر).");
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