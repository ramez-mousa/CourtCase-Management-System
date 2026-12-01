using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;

namespace CourtCaseSystem.Frontend.Views
{
    public partial class GeneralJudgeWindow : Window
    {
        private readonly ApiClient _api = new();
        private List<JudgeDto> _judges = new();
        private bool _isBusy;

        public GeneralJudgeWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            Cursor = busy ? Cursors.Wait : Cursors.Arrow;
            IsEnabled = !busy;
        }

        private async Task LoadDataAsync()
        {
            try
            {
                SetBusy(true);
                DgSubmitted.ItemsSource = await _api.GetSubmittedCasesAsync();
                _judges = await _api.GetJudgesAsync();
                LstJudges.ItemsSource = _judges;
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تحميل القضايا الواردة وقائمة القضاة:\n" + ex.Message, "خطأ اتصال", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;

            if (DgSubmitted.SelectedItem is not CaseFileDto selectedCase)
            {
                MessageBox.Show("يرجى تحديد قضية من الجدول أولاً.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedJudges = _judges.Where(j => j.IsSelected).ToList();
            if (selectedJudges.Count < 2 || selectedJudges.Count > 3)
            {
                MessageBox.Show("يجب اختيار من 2 إلى 3 قضاة فقط لتشكيل اللجنة القضائية.", "تشكيل غير مكتمل", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string names = string.Join("، ", selectedJudges.Select(j => j.FullName));
            var confirm = MessageBox.Show(
                $"هل تؤكد اعتماد القضية ({selectedCase.CaseNumber}) وإحالتها إلى اللجنة المؤلفة من:\n{names}؟",
                "تأكيد الإحالة للجنة",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                SetBusy(true);
                bool ok = await _api.AssignCommitteeAsync(selectedCase.CaseId, new ApproveAndAssignCommitteeRequest
                {
                    GeneralJudgeId = CurrentSession.CurrentUser?.UserId ?? 1,
                    JudgeIds = selectedJudges.Select(j => j.JudgeId).ToList()
                });

                if (ok)
                {
                    await LoadDataAsync();
                    MessageBox.Show("تم اعتماد القضية وإحالتها للجنة القضائية بنجاح.", "تمت الإحالة", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("تعذر إحالة القضية. تأكد من أن حالتها ما زالت بانتظار الفرز.", "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إحالة القضية:\n" + ex.Message, "خطأ اتصال", MessageBoxButton.OK, MessageBoxImage.Error);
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
