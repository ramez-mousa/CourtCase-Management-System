
using System;
using System.Collections.Generic;
using System.Globalization;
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
        private List<NotificationDto> _notifications = new();

        private CaseFileDto? _selectedCase;

        private bool _isBusy;

        public LawyerDashboardWindow()
        {
            InitializeComponent();

            BindLawyerIdentity();

            Loaded += async (_, _) => await LoadAllAsync();
        }

        private void BindLawyerIdentity()
        {
            var user = CurrentSession.CurrentUser;

            string code = string.IsNullOrWhiteSpace(user?.UserCode)
                ? "101-SY-LW"
                : user.UserCode.Trim();

            string fullName = string.IsNullOrWhiteSpace(user?.FullName)
                ? code
                : user.FullName.Trim();

            TxtLawyerFullName.Text = fullName;
            TxtLawyerCode.Text = code;

            TxtLawyerAvatar.Text = fullName.Length > 0
                ? fullName[0].ToString()
                : "م";
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;

            Cursor = busy ? Cursors.Wait : Cursors.Arrow;
            IsEnabled = !busy;
        }

        private async Task LoadAllAsync()
        {
            await LoadCasesAsync();
            await LoadNotificationsAsync();
        }

        private async Task LoadCasesAsync()
        {
            if (_isBusy)
                return;

            try
            {
                SetBusy(true);

                int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;

                _allCases = await _api.GetLawyerCasesAsync(lawyerId);

                DgLawyerCases.ItemsSource = _allCases;
                DgTrackingCases.ItemsSource = _allCases;

                TxtStatTotal.Text = _allCases.Count.ToString(
                    CultureInfo.InvariantCulture
                );

                TxtStatDraft.Text = _allCases.Count(
                    c => c.Status == CaseStatus.Draft
                ).ToString(CultureInfo.InvariantCulture);

                TxtStatActive.Text = _allCases.Count(
                    c =>
                        c.Status == CaseStatus.SubmittedToCourt ||
                        c.Status == CaseStatus.PendingDefense ||
                        c.Status == CaseStatus.UnderReview
                ).ToString(CultureInfo.InvariantCulture);

                TxtStatClosed.Text = _allCases.Count(
                    c => c.Status == CaseStatus.Closed
                ).ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل قضايا المحامي:\n" + ex.Message,
                    "خطأ في تحميل البيانات",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task LoadNotificationsAsync()
        {
            try
            {
                int userId = CurrentSession.CurrentUser?.UserId ?? 1;

                _notifications = await _api.GetNotificationsAsync(userId);

                DgNotifications.ItemsSource = _notifications;

                int unread = _notifications.Count(n => !n.IsRead);

                TxtUnreadCount.Text = unread.ToString(
                    CultureInfo.InvariantCulture
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل الإشعارات:\n" + ex.Message,
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }

        private void ResetNavStyles()
        {
            var inactiveBrush = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#B7DFD3")
            );

            BtnNavManage.Background = Brushes.Transparent;
            BtnNavManage.Foreground = inactiveBrush;

            BtnNavDefenseNotif.Background = Brushes.Transparent;
            BtnNavDefenseNotif.Foreground = inactiveBrush;

            BtnNavTracking.Background = Brushes.Transparent;
            BtnNavTracking.Foreground = inactiveBrush;
        }

        private void BtnNavManage_Click(object sender, RoutedEventArgs e)
        {
            ViewManageCases.Visibility = Visibility.Visible;
            ViewDefenseAndNotifications.Visibility = Visibility.Collapsed;
            ViewTrackingLog.Visibility = Visibility.Collapsed;

            ResetNavStyles();

            BtnNavManage.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#194D45")
            );

            BtnNavManage.Foreground = Brushes.White;

            TxtPageHeader.Text = "إدارة القضايا";

            TxtPageSubHeader.Text =
                "يمكنك من هنا إنشاء القضايا وحفظها كمسودات وتعديل بيانات القضايا المسموح بتعديلها.";

            if (Resources["ViewTransition"] is Storyboard sb)
                sb.Begin(this);
        }

        private async void BtnNavDefenseNotif_Click(
            object sender,
            RoutedEventArgs e)
        {
            ViewManageCases.Visibility = Visibility.Collapsed;
            ViewDefenseAndNotifications.Visibility = Visibility.Visible;
            ViewTrackingLog.Visibility = Visibility.Collapsed;

            ResetNavStyles();

            BtnNavDefenseNotif.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#194D45")
            );

            BtnNavDefenseNotif.Foreground = Brushes.White;

            TxtPageHeader.Text = "الإشعارات وطلبات الدفاع";

            TxtPageSubHeader.Text =
                "إدارة طلبات الدفاع والتعيين ومراجعة الإشعارات والتنبيهات الخاصة بالقضايا.";

            await LoadNotificationsAsync();

            if (Resources["ViewTransition"] is Storyboard sb)
                sb.Begin(this);
        }

        private void BtnNavTracking_Click(object sender, RoutedEventArgs e)
        {
            ViewManageCases.Visibility = Visibility.Collapsed;
            ViewDefenseAndNotifications.Visibility = Visibility.Collapsed;
            ViewTrackingLog.Visibility = Visibility.Visible;

            ResetNavStyles();

            BtnNavTracking.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#194D45")
            );

            BtnNavTracking.Foreground = Brushes.White;

            TxtPageHeader.Text = "متابعة القضايا والجلسات";

            TxtPageSubHeader.Text =
                "متابعة حالة القضية وعدد الجلسات والاطلاع على قرارات اللجنة والأحكام النهائية.";

            if (Resources["ViewTransition"] is Storyboard sb)
                sb.Begin(this);
        }

        private void TxtSearchTracking_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string query = TxtSearchTracking.Text.Trim();

            DgTrackingCases.ItemsSource = string.IsNullOrEmpty(query)
                ? _allCases
                : _allCases.Where(c =>
                    (c.CaseNumber?.Contains(
                        query,
                        StringComparison.OrdinalIgnoreCase
                    ) ?? false)
                    ||
                    (c.Title?.Contains(
                        query,
                        StringComparison.OrdinalIgnoreCase
                    ) ?? false)
                ).ToList();
        }

        private async void DgTrackingCases_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (DgTrackingCases.SelectedItem is not CaseFileDto brief)
                return;

            var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;

            TxtTrackCaseHeader.Text =
                $"{full.CaseNumber} - {full.Title}";

            TxtTrackStatus.Text =
                $"حالة القضية: {GetStatusArabic(full.Status)}";

            TxtTrackSessionsCount.Text =
                $"إجمالي عدد الجلسات: {full.CurrentSessionCount.ToString(CultureInfo.InvariantCulture)}";

            TxtTrackVerdict.Text =
                !string.IsNullOrWhiteSpace(full.VerdictText)
                    ? full.VerdictText
                    : "لم يصدر حكم نهائي في هذه القضية حتى الآن.";

            DgCaseSessions.ItemsSource =
                await _api.GetCaseSessionsAsync(brief.CaseId);
        }

        private string GetStatusArabic(CaseStatus status)
        {
            return status switch
            {
                CaseStatus.Draft => "مسودة",
                CaseStatus.SubmittedToCourt => "مقدمة إلى المحكمة",
                CaseStatus.PendingDefense => "بانتظار طلب الدفاع",
                CaseStatus.UnderReview => "قيد المراجعة",
                CaseStatus.Closed => "مغلقة",
                _ => status.ToString()
            };
        }

        private int GetSelectedCategoryId()
        {
            return CmbCategory.SelectedItem is ComboBoxItem item
                   && int.TryParse(item.Tag?.ToString(), out int value)
                ? value
                : 1;
        }

        private int GetSelectedLawyerType()
        {
            return CmbLawyerType.SelectedItem is ComboBoxItem item
                   && int.TryParse(item.Tag?.ToString(), out int value)
                ? value
                : 1;
        }

        private async void DgLawyerCases_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (DgLawyerCases.SelectedItem is not CaseFileDto brief)
                return;

            var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;

            _selectedCase = full;

            TxtTitle.Text = full.Title;
            TxtDescription.Text = full.Description;

            CmbCategory.SelectedIndex =
                Math.Clamp(full.CategoryId - 1, 0, 3);

            bool editable = full.CanEditByPlaintiff;

            BtnUpdateCase.IsEnabled = editable;

            TxtEditLockNotice.Text = editable
                ? "القضية متاحة للتعديل ويمكن تحديث بياناتها قبل تقديمها."
                : $"لا يمكن تعديل القضية حالياً بسبب حالتها ({GetStatusArabic(full.Status)}).";
        }

        private async void BtnCreate_Click(
            object sender,
            RoutedEventArgs e)
        {
            await SubmitNewCaseAsync(true);
        }

        private async void BtnSaveDraft_Click(
            object sender,
            RoutedEventArgs e)
        {
            await SubmitNewCaseAsync(false);
        }

        private async Task SubmitNewCaseAsync(bool submitImmediately)
        {
            if (_isBusy)
                return;

            if (string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show(
                    "يرجى إدخال عنوان القضية ووصفها قبل المتابعة.",
                    "بيانات غير مكتملة",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (submitImmediately)
            {
                var confirm = MessageBox.Show(
                    "هل أنت متأكد من تقديم القضية رسمياً إلى المحكمة؟",
                    "تأكيد تقديم القضية",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (confirm != MessageBoxResult.Yes)
                    return;
            }

            try
            {
                SetBusy(true);

                var created = await _api.CreateCaseAsync(
                    new CreateCaseRequest
                    {
                        LawyerId = CurrentSession.CurrentUser?.UserId ?? 1,
                        CategoryId = GetSelectedCategoryId(),
                        Title = TxtTitle.Text.Trim(),
                        Description = TxtDescription.Text.Trim(),
                        SubmitImmediately = submitImmediately
                    }
                );

                if (created != null)
                {
                    TxtTitle.Clear();
                    TxtDescription.Clear();

                    _selectedCase = null;

                    await LoadCasesAsync();

                    MessageBox.Show(
                        submitImmediately
                            ? "تم إنشاء القضية وتقديمها بنجاح."
                            : "تم حفظ القضية كمسودة بنجاح.",
                        "تمت العملية بنجاح",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "تعذر إنشاء القضية. يرجى المحاولة مرة أخرى.",
                        "خطأ",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء إنشاء القضية:\n" + ex.Message,
                    "خطأ في العملية",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnUpdate_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_isBusy)
                return;

            if (_selectedCase == null)
            {
                MessageBox.Show(
                    "يرجى اختيار قضية من الجدول أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (!_selectedCase.CanEditByPlaintiff)
            {
                MessageBox.Show(
                    "لا يسمح النظام بتعديل هذه القضية في حالتها الحالية.",
                    "التعديل غير متاح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show(
                    "يرجى إدخال عنوان القضية ووصفها.",
                    "بيانات غير مكتملة",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            try
            {
                SetBusy(true);

                bool ok = await _api.UpdateCaseAsync(
                    _selectedCase.CaseId,
                    new UpdateCaseRequest
                    {
                        LawyerId = CurrentSession.CurrentUser?.UserId ?? 1,
                        CategoryId = GetSelectedCategoryId(),
                        Title = TxtTitle.Text.Trim(),
                        Description = TxtDescription.Text.Trim(),
                        SubmitForReview = true
                    }
                );

                if (!ok)
                {
                    MessageBox.Show(
                        "تعذر تعديل القضية. قد تكون القضية غير متاحة للتعديل حالياً.",
                        "تعذر التعديل",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                await LoadCasesAsync();

                MessageBox.Show(
                    "تم تحديث بيانات القضية بنجاح.",
                    "تم التحديث",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحديث القضية:\n" + ex.Message,
                    "خطأ في العملية",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnRefreshNotifications_Click(
            object sender,
            RoutedEventArgs e)
        {
            await LoadNotificationsAsync();
        }

        private async void BtnMarkRead_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (DgNotifications.SelectedItem is not NotificationDto notification)
            {
                MessageBox.Show(
                    "يرجى اختيار إشعار أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            bool ok = await _api.MarkNotificationAsReadAsync(notification.Id);

            if (ok)
            {
                await LoadNotificationsAsync();

                MessageBox.Show(
                    "تم تحديد الإشعار كمقروء.",
                    "تم بنجاح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "تعذر تحديث حالة الإشعار.",
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private async void BtnSendDefenseRequest_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!int.TryParse(TxtDefenseCaseId.Text.Trim(), out int caseId) ||
                caseId <= 0)
            {
                MessageBox.Show(
                    "يرجى إدخال رقم قضية صحيح (CaseId).",
                    "رقم غير صالح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;

            bool ok = await _api.CreateDefenseRequestAsync(
                caseId,
                new CreateDefenseRequestDto
                {
                    LawyerId = lawyerId,
                    LawyerType = GetSelectedLawyerType(),
                    ClientNotes = TxtClientNotes.Text.Trim()
                }
            );

            MessageBox.Show(
                ok
                    ? "تم إرسال طلب الدفاع بنجاح."
                    : "تعذر إرسال طلب الدفاع.",
                ok ? "تم بنجاح" : "خطأ",
                MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Error
            );
        }

        private async void BtnAcceptDefense_Click(
            object sender,
            RoutedEventArgs e)
        {
            await RespondDefenseAsync(true);
        }

        private async void BtnRejectDefense_Click(
            object sender,
            RoutedEventArgs e)
        {
            await RespondDefenseAsync(false);
        }

        private async Task RespondDefenseAsync(bool accept)
        {
            if (!int.TryParse(TxtRequestId.Text.Trim(), out int requestId) ||
                requestId <= 0)
            {
                MessageBox.Show(
                    "يرجى إدخال رقم طلب صحيح (RequestId).",
                    "رقم غير صالح",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;

            bool ok = await _api.RespondToDefenseRequestAsync(
                requestId,
                new RespondDefenseRequestDto
                {
                    LawyerId = lawyerId,
                    IsAccepted = accept,
                    ResponseNote = TxtResponseNote.Text.Trim()
                }
            );

            MessageBox.Show(
                ok
                    ? accept
                        ? "تم قبول طلب الدفاع وإرسال الرد بنجاح."
                        : "تم رفض طلب الدفاع وإرسال الرد بنجاح."
                    : "تعذر إرسال الرد على الطلب.",
                ok ? "تم بنجاح" : "خطأ",
                MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Error
            );

            await LoadNotificationsAsync();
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
