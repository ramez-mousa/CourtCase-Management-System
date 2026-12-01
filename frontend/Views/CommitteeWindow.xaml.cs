using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class CommitteeWindow : Window
    {
        private readonly ApiClient _api = new();
        private CaseFileDto? _selectedCase;
        private bool _isBusy;

        public CommitteeWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadCasesAsync();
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
                int judgeId = CurrentSession.CurrentUser?.UserId ?? 2;
                DgAssigned.ItemsSource = await _api.GetCommitteeCasesAsync(judgeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل القضايا المحالة للجنة:\n" + ex.Message, "خطأ اتصال", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void DgAssigned_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgAssigned.SelectedItem is not CaseFileDto brief) return;

            try
            {
                Cursor = Cursors.Wait;
                var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
                _selectedCase = full;

                TxtCaseDetails.Text = $"{full.CaseNumber} - {full.Title}{Environment.NewLine}{full.Description}";
                TxtDecision.Text = full.VerdictText ?? string.Empty;

                int myId = CurrentSession.CurrentUser?.UserId ?? 2;
                var myMember = full.CommitteeMembers?.FirstOrDefault(m => m.JudgeId == myId);
                TxtNotes.Text = myMember?.Notes ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر جلب تفاصيل ملف القضية:\n" + ex.Message, "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                if (!_isBusy) Cursor = Cursors.Arrow;
            }
        }

        private async void BtnSaveNotes_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;

            if (_selectedCase == null)
            {
                MessageBox.Show("يرجى تحديد قضية أولاً.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                SetBusy(true);
                bool ok = await _api.SaveNotesAsync(_selectedCase.CaseId, new SaveJudgeNotesRequest
                {
                    JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,
                    Notes = TxtNotes.Text.Trim()
                });

                MessageBox.Show(
                    ok ? "تم حفظ ملاحظاتك القضائية بنجاح." : "تعذر حفظ الملاحظات (تأكد أنك عضو في لجنة هذه القضية).",
                    ok ? "تم الحفظ" : "خطأ",
                    MessageBoxButton.OK,
                    ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الملاحظات:\n" + ex.Message, "خطأ اتصال", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnSubmitDecision_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;

            if (_selectedCase == null || string.IsNullOrWhiteSpace(TxtDecision.Text))
            {
                MessageBox.Show("يرجى تحديد القضية وكتابة نص القرار النهائي.", "بيانات ناقصة", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"تحذير: إصدار الحكم النهائي سيؤدي إلى إغلاق ملف القضية ({_selectedCase.CaseNumber}) بشكل دائم.\nهل أنت متأكد من اعتماد الحكم وإغلاق القضية؟",
                "تأكيد إصدار الحكم النهائي",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                SetBusy(true);
                bool ok = await _api.SubmitDecisionAsync(_selectedCase.CaseId, new SubmitFinalDecisionRequest
                {
                    JudgeId = CurrentSession.CurrentUser?.UserId ?? 2,
                    VerdictText = TxtDecision.Text.Trim()
                });

                if (ok)
                {
                    await LoadCasesAsync();
                    MessageBox.Show("تم إصدار القرار النهائي وإغلاق القضية بنجاح.", "صدر الحكم", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("تعذر إصدار الحكم (تأكد أنك عضو في اللجنة وأن القضية قيد النظر).", "غير مسموح", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إصدار الحكم:\n" + ex.Message, "خطأ اتصال", MessageBoxButton.OK, MessageBoxImage.Error);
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
