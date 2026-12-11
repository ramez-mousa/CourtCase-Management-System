using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CourtCaseSystem.Frontend.Helpers;
using CourtCaseSystem.Frontend.Models;
using CourtCaseSystem.Frontend.Services;
namespace CourtCaseSystem.Frontend.Views {
public partial class GeneralJudgeWindow : Window {
private readonly ApiClient _api = new();
private List<CaseFileDto> _cases = new();
private List<JudgeDto> _recommendedJudges = new();
private CaseFileDto? _selectedCase;
public GeneralJudgeWindow() { InitializeComponent(); BindJudgeIdentity(); Loaded += async (_, _) => await LoadDataAsync(); }
private void BindJudgeIdentity() {
var user = CurrentSession.CurrentUser;
string code = string.IsNullOrWhiteSpace(user?.UserCode) ? "JDG-01" : user.UserCode.Trim();
TxtJudgeFullName.Text = string.IsNullOrWhiteSpace(user?.FullName) ? code : user.FullName.Trim();
TxtJudgeCode.Text = code;
}
private async Task LoadDataAsync() {
_cases = await _api.GetSubmittedCasesAsync();
DgSubmittedCases.ItemsSource = _cases;
TxtPendingCasesCount.Text = _cases.Count.ToString();
await LoadAvailableLawyersAsync();
}
private int? GetLawyerTypeFilter() => CmbLawyerTypeFilter.SelectedItem is ComboBoxItem item && int.TryParse(item.Tag?.ToString(), out int v) && v > 0 ? v : null;
private async Task LoadAvailableLawyersAsync() { CmbAvailableLawyers.ItemsSource = await _api.GetAvailableLawyersAsync(GetLawyerTypeFilter()); }
private async void CmbLawyerTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (IsLoaded) await LoadAvailableLawyersAsync(); }
private async void DgSubmittedCases_SelectionChanged(object sender, SelectionChangedEventArgs e) {
if (DgSubmittedCases.SelectedItem is not CaseFileDto c) return;
_selectedCase = c;
TxtSelectedCaseTitle.Text = $"{c.CaseNumber} - {c.Title} ({c.DisplayCategory})";
_recommendedJudges = await _api.GetRecommendedJudgesAsync(c.CategoryId);
DgRecommendedJudges.ItemsSource = _recommendedJudges;
}
private async void BtnApproveAssign_Click(object sender, RoutedEventArgs e) {
if (_selectedCase == null) { MessageBox.Show("ں¦¢© çàï، ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
var selectedIds = _recommendedJudges.Where(j => j.IsSelected).Select(j => j.JudgeId).ToList();
if (selectedIds.Count == 0) { MessageBox.Show("ں¦¢© çںàïںٌ يں¥§ںٌ مéî ںéڑçé éé¤ë،.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
bool ok = await _api.AssignCommitteeAsync(_selectedCase.CaseId, new ApproveAndAssignCommitteeRequest { GeneralJudgeId = CurrentSession.CurrentUser?.UserId ?? 1, JudgeIds = selectedIds });
MessageBox.Show(ok ? "¢ê ںم¢êں§ ںéçàï، ي¢¬èïé ںéé¤ë،  ë¤ں¥." : "¢م¨© ںم¢êں§ ںéçàï،.", ok ? "ë¤ں¥" : "¦لڑ", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Error);
if (ok) await LoadDataAsync();
}
private async void BtnAppointLawyer_Click(object sender, RoutedEventArgs e) {
if (_selectedCase == null) { MessageBox.Show("ں¦¢© çàï، ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
if (CmbAvailableLawyers.SelectedValue is not int lawyerId || lawyerId <= 0) { MessageBox.Show("ں¦¢© ê¥ںêïںٌ ê¢ں¥ںٌ ڑيéںٌ.", "¢ë ïى", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
bool ok = await _api.AppointLawyerAsync(_selectedCase.CaseId, new AppointLawyerRequestDto { JudgeId = CurrentSession.CurrentUser?.UserId ?? 1, LawyerId = lawyerId });
MessageBox.Show(ok ? "¢ê ‌©«ںé لé  ںéںë¢§ں  ي‌¬مں© ںéê¥ںêï." : "¢م¨© ‌©«ںé لé  ںéںë¢§ں .", ok ? "ë¤ں¥" : "¦لڑ", MessageBoxButton.OK, ok ? MessageBoxImage.Information : MessageBoxImage.Error);
}
private async void BtnRefresh_Click(object sender, RoutedEventArgs e) => await LoadDataAsync();
private void BtnLogout_Click(object sender, RoutedEventArgs e) { CurrentSession.CurrentUser = null; new LoginWindow().Show(); Close(); }
}
}