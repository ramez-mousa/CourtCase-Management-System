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
namespace CourtCaseSystem.Frontend.Views {
public partial class LawyerDashboardWindow : Window {
private readonly ApiClient _api = new();
private List<CaseFileDto> _allCases = new();
private List<NotificationDto> _notifications = new();
private CaseFileDto? _selectedCase;
private bool _isBusy;
public LawyerDashboardWindow() { InitializeComponent(); BindLawyerIdentity(); Loaded += async (_, _) => await LoadAllAsync(); }
private void BindLawyerIdentity() {
var user = CurrentSession.CurrentUser;
string code = string.IsNullOrWhiteSpace(user?.UserCode) ? "101-SY-LW" : user.UserCode.Trim();
string fullName = string.IsNullOrWhiteSpace(user?.FullName) ? code : user.FullName.Trim();
TxtLawyerFullName.Text = fullName; TxtLawyerCode.Text = code; TxtLawyerAvatar.Text = fullName.Length > 0 ? fullName[0].ToString() : "ê";
}
private void SetBusy(bool busy) { _isBusy = busy; Cursor = busy ? Cursors.Wait : Cursors.Arrow; IsEnabled = !busy; }
private async Task LoadAllAsync() { await LoadCasesAsync(); await LoadNotificationsAsync(); }
private async Task LoadCasesAsync() {
try {
SetBusy(true);
int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;
_allCases = await _api.GetLawyerCasesAsync(lawyerId);
DgLawyerCases.ItemsSource = _allCases; DgTrackingCases.ItemsSource = _allCases;
TxtStatTotal.Text = _allCases.Count.ToString();
TxtStatDraft.Text = _allCases.Count(c => c.Status == CaseStatus.Draft).ToString();
TxtStatActive.Text = _allCases.Count(c => c.Status == CaseStatus.SubmittedToCourt || c.Status == CaseStatus.PendingDefense || c.Status == CaseStatus.UnderReview).ToString();
TxtStatClosed.Text = _allCases.Count(c => c.Status == CaseStatus.Closed).ToString();
} catch (Exception ex) { MessageBox.Show("¢م¨© ¢¥êïé çں‍ê، ںéçàںïں êë ںé¦ں§ê:\n" + ex.Message, "¦لڑ ں¢­ںé", MessageBoxButton.OK, MessageBoxImage.Error);
} finally { SetBusy(false); }
}
private async Task LoadNotificationsAsync() {
try {
int userId = CurrentSession.CurrentUser?.UserId ?? 1;
_notifications = await _api.GetNotificationsAsync(userId);
DgNotifications.ItemsSource = _notifications;
int unread = _notifications.Count(n => !n.IsRead);
TxtUnreadCount.Text = unread.ToString();
} catch { }
}
private void ResetNavStyles() {
BtnNavManage.Background = Brushes.Transparent; BtnNavManage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B7DFD3"));
BtnNavDefenseNotif.Background = Brushes.Transparent; BtnNavDefenseNotif.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B7DFD3"));
BtnNavTracking.Background = Brushes.Transparent; BtnNavTracking.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B7DFD3"));
}
private void BtnNavManage_Click(object sender, RoutedEventArgs e) {
ViewManageCases.Visibility = Visibility.Visible; ViewDefenseAndNotifications.Visibility = Visibility.Collapsed; ViewTrackingLog.Visibility = Visibility.Collapsed;
ResetNavStyles(); BtnNavManage.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#194D45")); BtnNavManage.Foreground = Brushes.White;
TxtPageHeader.Text = "‌§ں©، ںéçàںïں يںé§مںيî ںéçàں‍ï،"; TxtPageSubHeader.Text = "«¤‘é §ميî ¤§ï§،? ں¥هâىں èê«ي§،? ڑي م§‘é  ïںëں¢ ںéçàںïں هï ¥ںé¢ï ںéê«ي§، يںéê©«é، هçل.";
if (Resources["ViewTransition"] is Storyboard sb) sb.Begin(this);
}
private async void BtnNavDefenseNotif_Click(object sender, RoutedEventArgs e) {
ViewManageCases.Visibility = Visibility.Collapsed; ViewDefenseAndNotifications.Visibility = Visibility.Visible; ViewTrackingLog.Visibility = Visibility.Collapsed;
ResetNavStyles(); BtnNavDefenseNotif.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#194D45")); BtnNavDefenseNotif.Foreground = Brushes.White;
TxtPageHeader.Text = "ںé¢يèïé يںé‌¬مں©ں¢ ںéçàں‍ï،"; TxtPageSubHeader.Text = "‌§ں©، لé ں¢ ںé¢يèïé يںéںë¢§ں  يê¢ں م، ںé‌¬مں©ں¢ ںéهي©ï، ééçàںïں.";
await LoadNotificationsAsync();
if (Resources["ViewTransition"] is Storyboard sb) sb.Begin(this);
}
private void BtnNavTracking_Click(object sender, RoutedEventArgs e) {
ViewManageCases.Visibility = Visibility.Collapsed; ViewDefenseAndNotifications.Visibility = Visibility.Collapsed; ViewTrackingLog.Visibility = Visibility.Visible;
ResetNavStyles(); BtnNavTracking.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#194D45")); BtnNavTracking.Foreground = Brushes.White;
TxtPageHeader.Text = "«¤é ںéê¢ں م، يںé¤é«ں¢ يںéڑ¥èںê"; TxtPageSubHeader.Text = "¢ں م ê©ں¥é ںéçàï، يم§ں§ ںé¤é«ں¢ يêëليç ںé¥èê ںé­ں§© مë ںéé¤ë،.";
if (Resources["ViewTransition"] is Storyboard sb) sb.Begin(this);
}
private void TxtSearchTracking_TextChanged(object sender, TextChangedEventArgs e) {
string q = TxtSearchTracking.Text.Trim();
DgTrackingCases.ItemsSource = string.IsNullOrEmpty(q) ? _allCases : _allCases.Where(c => (c.CaseNumber?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) || (c.Title?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
}
private async void DgTrackingCases_SelectionChanged(object sender, SelectionChangedEventArgs e) {
if (DgTrackingCases.SelectedItem is not CaseFileDto brief) return;
var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
TxtTrackCaseHeader.Text = $"{full.CaseNumber} - {full.Title}";
TxtTrackStatus.Text = $"ںéê©¥é، ںé¥ںéï،: {full.Status}";
TxtTrackSessionsCount.Text = $"م§§ ںé¤é«ں¢ ںéêëمç§،: {full.CurrentSessionCount}";
TxtTrackVerdict.Text = !string.IsNullOrWhiteSpace(full.VerdictText) ? full.VerdictText : "éê ï­§© ¥èê ëىں‍ï هï ى¨ى ںéçàï،  م§.";
DgCaseSessions.ItemsSource = await _api.GetCaseSessionsAsync(brief.CaseId);
}
private int GetSelectedCategoryId() => CmbCategory.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int val) ? val : 1;
private int GetSelectedLawyerType() => CmbLawyerType.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int val) ? val : 1;
private async void DgLawyerCases_SelectionChanged(object sender, SelectionChangedEventArgs e) {
if (DgLawyerCases.SelectedItem is not CaseFileDto brief) return;
var full = await _api.GetCaseDetailsAsync(brief.CaseId) ?? brief;
_selectedCase = full; TxtTitle.Text = full.Title; TxtDescription.Text = full.Description; CmbCategory.SelectedIndex = Math.Clamp(full.CategoryId - 1, 0, 3);
bool editable = full.CanEditByPlaintiff;
BtnUpdateCase.IsEnabled = editable;
TxtEditLockNotice.Text = editable ? "ںéçàï، çں é، éé¢م§ïé ¥ںéïںٌ (ê«ي§، ڑي ê©«é،)." : $"ںé¢م§ïé êçهé éڑë ¥ںé، ںéçàï، ({full.Status}) ¢¤ںيھ¢ ê©¥é، ںé‌©«ںé.";
}
private async void BtnCreate_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(true);
private async void BtnSaveDraft_Click(object sender, RoutedEventArgs e) => await SubmitNewCaseAsync(false);
private async Task SubmitNewCaseAsync(bool submitImmediately) {
if (_isBusy) return;
if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text)) { MessageBox.Show("ï©¤î ‌§¦ںé مëيںë ںéçàï، ي¢هں­ïéىں èںêé،.", " ïںëں¢ ëںç­،", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (submitImmediately) { var confirm = MessageBox.Show("ىé ڑë¢ ê¢ڑè§ êë ‌©«ںé ںé§ميî ©«êïںٌ ‌éî ںéê¥èê،?", "¢ڑèï§ ‌©«ںé ںé§ميî", MessageBoxButton.YesNo, MessageBoxImage.Question); if (confirm != MessageBoxResult.Yes) return; }
try { SetBusy(true); var created = await _api.CreateCaseAsync(new CreateCaseRequest { LawyerId = CurrentSession.CurrentUser?.UserId ?? 1, CategoryId = GetSelectedCategoryId(), Title = TxtTitle.Text.Trim(), Description = TxtDescription.Text.Trim(), SubmitImmediately = submitImmediately }); if (created != null) { TxtTitle.Clear(); TxtDescription.Clear(); _selectedCase = null; await LoadCasesAsync(); MessageBox.Show(submitImmediately ? "¢ê ‌ë¬ںک ںéçàï، ي‌©«ںéىں ééê¥èê،  ë¤ں¥." : "¢ê ¥هâ ںéçàï، èê«ي§،  ë¤ں¥.", "ë¤ں¥", MessageBoxButton.OK, MessageBoxImage.Information); } else MessageBox.Show("¢م¨© ¥هâ ںéçàï، هï ںé«ï©ه©.", "¦لڑ", MessageBoxButton.OK, MessageBoxImage.Error); } catch (Exception ex) { MessageBox.Show("¥§£ ¦لڑ ڑ£ëںک ‌©«ںé ںé ïںëں¢:\n" + ex.Message, "¦لڑ ں¢­ںé", MessageBoxButton.OK, MessageBoxImage.Error); } finally { SetBusy(false); }
}
private async void BtnUpdate_Click(object sender, RoutedEventArgs e) {
if (_isBusy) return;
if (_selectedCase == null) { MessageBox.Show("ï©¤î ں¦¢ïں© çàï، êë ںé¤§يé ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (!_selectedCase.CanEditByPlaintiff) { MessageBox.Show("ïُ«ê¥ ééê¥ںêï ںéê§مï  ںé¢م§ïé هï ¥ںé¢ï ںéê«ي§، يںéê©«é، هçل.", "نï© ê«êي¥", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text)) { MessageBox.Show("ï©¤î ‌§¦ںé مëيںë ںéçàï، ي¢هں­ïéىں.", " ïںëں¢ ëںç­،", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
try { SetBusy(true); bool ok = await _api.UpdateCaseAsync(_selectedCase.CaseId, new UpdateCaseRequest { LawyerId = CurrentSession.CurrentUser?.UserId ?? 1, CategoryId = GetSelectedCategoryId(), Title = TxtTitle.Text.Trim(), Description = TxtDescription.Text.Trim(), SubmitForReview = true }); if (!ok) { MessageBox.Show("¢م¨© ¢م§ïé ںéçàï، ڑي ڑëىں ڑ­ ¥¢ نï© çں é، éé¢م§ïé.", "نï© ê«êي¥", MessageBoxButton.OK, MessageBoxImage.Warning); return; } await LoadCasesAsync(); MessageBox.Show("¢ê ¢¥§ï£  ïںëں¢ ںéçàï،  ë¤ں¥.", "ë¤ں¥ ںé¢¥§ï£", MessageBoxButton.OK, MessageBoxImage.Information); } catch (Exception ex) { MessageBox.Show("¥§£ ¦لڑ ڑ£ëںک ¢¥§ï£ ںéçàï،:\n" + ex.Message, "¦لڑ ں¢­ںé", MessageBoxButton.OK, MessageBoxImage.Error); } finally { SetBusy(false); }
}
private async void BtnRefreshNotifications_Click(object sender, RoutedEventArgs e) => await LoadNotificationsAsync();
private async void BtnMarkRead_Click(object sender, RoutedEventArgs e) {
if (DgNotifications.SelectedItem is not NotificationDto n) { MessageBox.Show("ں¦¢© ‌¬مں©ںٌ ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (await _api.MarkNotificationAsReadAsync(n.Id)) await LoadNotificationsAsync();
}
private async void BtnSendDefenseRequest_Click(object sender, RoutedEventArgs e) {
if (!int.TryParse(TxtDefenseCaseId.Text.Trim(), out int caseId) || caseId <= 0) { MessageBox.Show("ڑ§¦é ©çê ںéçàï، (CaseId)  ¬èé ­¥ï¥.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;
bool ok = await _api.CreateDefenseRequestAsync(caseId, new CreateDefenseRequestDto { LawyerId = lawyerId, LawyerType = GetSelectedLawyerType(), ClientNotes = TxtClientNotes.Text.Trim() });
MessageBox.Show(ok ? "¢ê ‌©«ںé لé  ںé¢يèïé  ë¤ں¥." : "¢م¨© ‌©«ںé لé  ںé¢يèïé.", ok ? "ë¤ں¥" : "¦لڑ", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Error);
}
private async void BtnAcceptDefense_Click(object sender, RoutedEventArgs e) => await RespondDefenseAsync(true);
private async void BtnRejectDefense_Click(object sender, RoutedEventArgs e) => await RespondDefenseAsync(false);
private async Task RespondDefenseAsync(bool accept) {
if (!int.TryParse(TxtRequestId.Text.Trim(), out int reqId) || reqId <= 0) { MessageBox.Show("ڑ§¦é ©çê ںéلé  (RequestId)  ¬èé ­¥ï¥.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
int lawyerId = CurrentSession.CurrentUser?.UserId ?? 1;
bool ok = await _api.RespondToDefenseRequestAsync(reqId, new RespondDefenseRequestDto { LawyerId = lawyerId, IsAccepted = accept, ResponseNote = TxtResponseNote.Text.Trim() });
MessageBox.Show(ok ? (accept ? "¢ê ç يé ںéلé  ي‌¬مں© ںéçںàï." : "¢ê ©هà ںéلé  ي‌¬مں© ںéçںàï.") : "¢م¨© ¢«¤ïé ںé©§.", ok ? "ë¤ں¥" : "¦لڑ", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Error);
await LoadNotificationsAsync();
}
private void BtnLogout_Click(object sender, RoutedEventArgs e) { CurrentSession.CurrentUser = null; new LoginWindow().Show(); Close(); }
}
}