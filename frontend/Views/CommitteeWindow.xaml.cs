using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;
namespace CourtCaseSystem.Frontend.Views {
public partial class CommitteeWindow : Window {
private readonly ApiClient _api = new();
private List<CaseFileDto> _cases = new();
private CaseFileDto? _selectedCase;
public CommitteeWindow() { InitializeComponent(); BindJudgeIdentity(); TxtNextSessionDate.Text = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd HH:mm"); Loaded += async (_, _) => await LoadCasesAsync(); }
private void BindJudgeIdentity() {
var user = CurrentSession.CurrentUser;
string code = string.IsNullOrWhiteSpace(user?.UserCode) ? "JDG-02" : user.UserCode.Trim();
TxtCommitteeJudgeName.Text = string.IsNullOrWhiteSpace(user?.FullName) ? code : user.FullName.Trim();
TxtCommitteeJudgeCode.Text = code;
}
private async Task LoadCasesAsync() {
int judgeId = CurrentSession.CurrentUser?.UserId ?? 2;
_cases = await _api.GetCommitteeCasesAsync(judgeId);
DgCommitteeCases.ItemsSource = _cases;
}
private async void DgCommitteeCases_SelectionChanged(object sender, SelectionChangedEventArgs e) {
if (DgCommitteeCases.SelectedItem is not CaseFileDto c) return;
_selectedCase = await _api.GetCaseDetailsAsync(c.CaseId) ?? c;
TxtSelectedCommitteeCase.Text = $"{_selectedCase.CaseNumber} - {_selectedCase.Title}";
TxtSessionCounter.Text = _selectedCase.CurrentSessionCount.ToString();
TxtVerdict.Text = _selectedCase.VerdictText ?? string.Empty;
bool isClosed = _selectedCase.Status == CaseStatus.Closed;
BtnScheduleNext.IsEnabled = !isClosed;
BtnSubmitVerdict.IsEnabled = !isClosed;
TxtCaseLockStatus.Text = isClosed ? "ںéçàï، êنéç، ëىں‍ïںٌ  م§ ںé¥èê? éں ïêèë ‌àںه، ¤é«ں¢ ¤§ï§،." : "ںéçàï، çï§ ںéëâ© يïêèë ¤§يé، ںé¤é«ں¢ ڑي ‌­§ں© ںé¥èê.";
DgSessions.ItemsSource = await _api.GetCaseSessionsAsync(_selectedCase.CaseId);
}
private async void BtnScheduleNext_Click(object sender, RoutedEventArgs e) {
if (_selectedCase == null) { MessageBox.Show("ں¦¢© çàï، ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (_selectedCase.Status == CaseStatus.Closed) { MessageBox.Show("ںéçàï، êنéç، ëىں‍ïںٌ يéں ïêèë ¤§يé، ¤é«، ¤§ï§،.", "êçهé", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (!DateTime.TryParse(TxtNextSessionDate.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime nextDt) && !DateTime.TryParse(TxtNextSessionDate.Text.Trim(), out nextDt)) { MessageBox.Show("ڑ§¦é ¢ں©ï¦ ييç¢ ںé¤é«، ںéçں§ê،  ¬èé ­¥ï¥.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
var resp = await _api.ScheduleNextSessionAsync(_selectedCase.CaseId, new ScheduleNextSessionRequest { JudgeId = CurrentSession.CurrentUser?.UserId ?? 2, CurrentSessionNotes = TxtSessionNotes.Text.Trim(), NextSessionDate = nextDt, IsVerdictSession = ChkIsVerdictSession.IsChecked == true });
if (resp != null) {
MessageBox.Show(string.IsNullOrWhiteSpace(resp.Message) ? $"¢ê¢ ¤§يé، ںé¤é«، ©çê ({resp.SessionNumber})  ë¤ں¥." : resp.Message, "ë¤ں¥", MessageBoxButton.OK, MessageBoxImage.Information);
TxtSessionNotes.Clear();
await LoadCasesAsync();
DgSessions.ItemsSource = await _api.GetCaseSessionsAsync(_selectedCase.CaseId);
TxtSessionCounter.Text = resp.SessionNumber.ToString();
} else MessageBox.Show("¢م¨© ¤§يé، ںé¤é«، ںéçں§ê،.", "¦لڑ", MessageBoxButton.OK, MessageBoxImage.Error);
}
private async void BtnSubmitVerdict_Click(object sender, RoutedEventArgs e) {
if (_selectedCase == null) { MessageBox.Show("ں¦¢© çàï، ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (string.IsNullOrWhiteSpace(TxtVerdict.Text)) { MessageBox.Show("ڑ§¦é êëليç ںé¥èê ںéëىں‍ï.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
bool ok = await _api.SubmitDecisionAsync(_selectedCase.CaseId, new SubmitFinalDecisionRequest { JudgeId = CurrentSession.CurrentUser?.UserId ?? 2, VerdictText = TxtVerdict.Text.Trim() });
MessageBox.Show(ok ? "¢ê ‌­§ں© ںé¥èê ںéëىں‍ï ي‌نéںç ںéçàï،." : "¢م¨© ‌­§ں© ںé¥èê.", ok ? "ë¤ں¥" : "¦لڑ", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Error);
if (ok) { await LoadCasesAsync(); BtnScheduleNext.IsEnabled = false; BtnSubmitVerdict.IsEnabled = false; TxtCaseLockStatus.Text = "ںéçàï، êنéç، ëىں‍ïںٌ  م§ ںé¥èê? éں ïêèë ‌àںه، ¤é«ں¢ ¤§ï§،."; }
}
private async void BtnRefresh_Click(object sender, RoutedEventArgs e) => await LoadCasesAsync();
private void BtnLogout_Click(object sender, RoutedEventArgs e) { CurrentSession.CurrentUser = null; new LoginWindow().Show(); Close(); }
}
}