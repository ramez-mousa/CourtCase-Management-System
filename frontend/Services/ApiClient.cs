using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using CourtCaseSystem.Frontend.Models;
namespace CourtCaseSystem.Frontend.Services {
public class ApiClient {
public static bool UseDemoFallback { get; set; } = false;
public static string ApiBaseUrl { get; set; } = "http://localhost:5062/";
private readonly HttpClient _http;
private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };
private static readonly List<JudgeDto> _demoJudges = new() {
new JudgeDto { JudgeId = 1, JudgeCode = "JDG-01", FullName = "JDG-01 (ιηΰο ιγκ)", IsGeneralJudge = true, SpecialtyCategoryId = 1, SpecialtyName = "¤λοΆ", ActiveCasesCount = 0, WorkloadStatus = "κΆε©δ" },
new JudgeDto { JudgeId = 2, JudgeCode = "JDG-02", FullName = "JDG-02 (γΰν ι¤λ΅)", SpecialtyCategoryId = 1, SpecialtyName = "¤λοΆ", ActiveCasesCount = 1, WorkloadStatus = "κΆε©δ" },
new JudgeDto { JudgeId = 3, JudgeCode = "JDG-03", FullName = "JDG-03 (γΰν ι¤λ΅)", SpecialtyCategoryId = 2, SpecialtyName = "¤λ¥", ActiveCasesCount = 2, WorkloadStatus = "κΆν«α" },
new JudgeDto { JudgeId = 4, JudgeCode = "JDG-04", FullName = "JDG-04 (γΰν ι¤λ΅)", SpecialtyCategoryId = 3, SpecialtyName = "κ§λο΅ Ά¤©ο΅", ActiveCasesCount = 1, WorkloadStatus = "κΆε©δ" }
};
private static readonly List<CaseFileDto> _demoCases = new() {
new CaseFileDto { CaseId = 1, CaseNumber = "CASE-2026-0001", LawyerId = 1, LawyerName = "101-SY-LW", PlaintiffLawyerId = 1, CategoryId = 3, CategoryName = "ηΰο κ§λο΅ νΆ¤©ο΅", Title = "§γνξ και ΅ κιο΅ Ά¤©ο΅", Description = "νηγ ιλªγ ιΆ¤©ο ινιξ", Status = CaseStatus.Draft, CreatedAt = DateTime.Now.AddDays(-2) },
new CaseFileDto { CaseId = 2, CaseNumber = "CASE-2026-0002", LawyerId = 1, LawyerName = "101-SY-LW", PlaintiffLawyerId = 1, CategoryId = 4, CategoryName = "ηΰο §©ο΅", Title = "αγλ  η©© §©ο", Description = "νηγ ιαγλ ι§©ο", Status = CaseStatus.SubmittedToCourt, CreatedAt = DateTime.Now.AddDays(-1) },
new CaseFileDto { CaseId = 3, CaseNumber = "CASE-2026-0003", LawyerId = 1, LawyerName = "101-SY-LW", PlaintiffLawyerId = 1, CategoryId = 1, CategoryName = "¤λοΆ", Title = "ηΰο΅ ¤λο΅ ηο§ ιλβ©", Description = "κιε ιηΰο΅ ικ¥ι΅ ιι¤λ΅", Status = CaseStatus.UnderReview, CurrentSessionCount = 1, CreatedAt = DateTime.Now }
};
public ApiClient() { _http = new HttpClient { BaseAddress = new Uri(ApiBaseUrl), Timeout = TimeSpan.FromSeconds(30) }; }
public async Task<UserSessionDto?> LoginAsync(string userCode, string password) {
if (UseDemoFallback) {
string code = userCode.Trim().ToUpper();
if (code == "101-SY-LW" || code == "LAWYER") return new UserSessionDto { UserId = 1, UserCode = "101-SY-LW", FullName = "101-SY-LW", Role = UserRole.Lawyer };
if (code == "JDG-01" || code == "JUDGE") return new UserSessionDto { UserId = 1, UserCode = "JDG-01", FullName = "JDG-01", Role = UserRole.GeneralJudge };
if (code.StartsWith("JDG-") || code == "COMMITTEE") return new UserSessionDto { UserId = 2, UserCode = code, FullName = code, Role = UserRole.CommitteeJudge };
return null;
}
try {
var res = await _http.PostAsJsonAsync("api/Auth/login", new LoginRequest { UserCode = userCode, Password = password });
if (!res.IsSuccessStatusCode) return null;
return await res.Content.ReadFromJsonAsync<UserSessionDto>(_jsonOptions);
} catch (HttpRequestException) { throw new Exception($"Άγ¨© ιΆ­ι  ι¦§κ ^({ApiBaseUrl}^). Άθ§ λ κ¬©νγ CourtCase.API ογκι ¥ιορ.");
} catch (TaskCanceledException) { throw new Exception("λΆμΆ κμι΅ ιΆ­ι  ι¦§κ."); }
}
public async Task<List<CaseFileDto>> GetLawyerCasesAsync(int lawyerId) {
if (UseDemoFallback) return _demoCases.Where(c => c.LawyerId == lawyerId || c.DefendantLawyerId == lawyerId).ToList();
try { return await _http.GetFromJsonAsync<List<CaseFileDto>>($"api/Cases?lawyerId={lawyerId}", _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<CaseFileDto?> GetCaseDetailsAsync(int caseId) {
if (UseDemoFallback) return _demoCases.FirstOrDefault(c => c.CaseId == caseId);
try { return await _http.GetFromJsonAsync<CaseFileDto>($"api/Cases/{caseId}", _jsonOptions); } catch { return null; }
}
public async Task<CaseFileDto?> CreateCaseAsync(CreateCaseRequest req) {
if (UseDemoFallback) {
var item = new CaseFileDto { CaseId = _demoCases.Count + 1, CaseNumber = $"CASE-2026-{_demoCases.Count + 1:D4}", LawyerId = req.LawyerId, PlaintiffLawyerId = req.LawyerId, LawyerName = "101-SY-LW", CategoryId = req.CategoryId, Title = req.Title, Description = req.Description, Status = req.SubmitImmediately ? CaseStatus.SubmittedToCourt : CaseStatus.Draft, CreatedAt = DateTime.Now };
_demoCases.Add(item); return item;
}
var res = await _http.PostAsJsonAsync("api/Cases", req);
return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<CaseFileDto>(_jsonOptions) : null;
}
public async Task<bool> UpdateCaseAsync(int caseId, UpdateCaseRequest req) {
if (UseDemoFallback) {
var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
if (c == null || !c.CanEditByPlaintiff) return false;
c.CategoryId = req.CategoryId; c.Title = req.Title; c.Description = req.Description; c.Status = req.SubmitForReview ? CaseStatus.SubmittedToCourt : CaseStatus.Draft; return true;
}
var res = await _http.PutAsJsonAsync($"api/Cases/{caseId}", req);
return res.IsSuccessStatusCode;
}
public async Task<List<CaseFileDto>> GetSubmittedCasesAsync() {
if (UseDemoFallback) return _demoCases.Where(c => c.Status == CaseStatus.SubmittedToCourt || c.Status == CaseStatus.PendingDefense).ToList();
try { var all = await _http.GetFromJsonAsync<List<CaseFileDto>>("api/Cases", _jsonOptions) ?? new(); return all.Where(c => c.Status == CaseStatus.SubmittedToCourt || c.Status == CaseStatus.PendingDefense).ToList(); } catch { return new(); }
}
public async Task<List<JudgeDto>> GetJudgesAsync() {
if (UseDemoFallback) return _demoJudges.Select(j => new JudgeDto { JudgeId = j.JudgeId, JudgeCode = j.JudgeCode, FullName = j.FullName, IsGeneralJudge = j.IsGeneralJudge, SpecialtyCategoryId = j.SpecialtyCategoryId, SpecialtyName = j.SpecialtyName, ActiveCasesCount = j.ActiveCasesCount, WorkloadStatus = j.WorkloadStatus }).ToList();
try { return await _http.GetFromJsonAsync<List<JudgeDto>>("api/Committee/judges", _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<List<JudgeDto>> GetRecommendedJudgesAsync(int? categoryId = null) {
string url = categoryId.HasValue ? $"api/Committee/judges/recommended?categoryId={categoryId.Value}" : "api/Committee/judges/recommended";
if (UseDemoFallback) {
var q = _demoJudges.Where(j => !j.IsGeneralJudge && (!categoryId.HasValue || j.SpecialtyCategoryId == categoryId.Value)).OrderBy(j => j.ActiveCasesCount).ToList();
return q;
}
try { return await _http.GetFromJsonAsync<List<JudgeDto>>(url, _jsonOptions) ?? new(); } catch { return await GetJudgesAsync(); }
}
public async Task<bool> AssignCommitteeAsync(int caseId, ApproveAndAssignCommitteeRequest req) {
if (UseDemoFallback) {
var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
if (c == null) return false;
c.Status = CaseStatus.UnderReview; c.ApprovedAt = DateTime.Now; return true;
}
var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/assign", req);
return res.IsSuccessStatusCode;
}
public async Task<List<AvailableLawyerDto>> GetAvailableLawyersAsync(int? lawyerType = null) {
string url = lawyerType.HasValue ? $"api/Lawyers/available?lawyerType={lawyerType.Value}" : "api/Lawyers/available";
if (UseDemoFallback) {
var list = new List<AvailableLawyerDto> {
new AvailableLawyerDto { LawyerId = 5, LawyerCode = "102-SY-LW", FullName = "κ¥κο κ¥θκ΅ κΆ¥", LawyerType = 1, IsAvailable = true },
new AvailableLawyerDto { LawyerId = 7, LawyerCode = "103-SY-LW", FullName = "κ¥κο §εγ ¥© κΆ¥", LawyerType = 2, IsAvailable = true }
};
return lawyerType.HasValue ? list.Where(x => x.LawyerType == lawyerType.Value).ToList() : list;
}
try { return await _http.GetFromJsonAsync<List<AvailableLawyerDto>>(url, _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<bool> CreateDefenseRequestAsync(int caseId, CreateDefenseRequestDto req) {
if (UseDemoFallback) return true;
var res = await _http.PostAsJsonAsync($"api/Cases/{caseId}/defense-request", req);
return res.IsSuccessStatusCode;
}
public async Task<bool> AppointLawyerAsync(int caseId, AppointLawyerRequestDto req) {
if (UseDemoFallback) return true;
var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/appoint-lawyer", req);
return res.IsSuccessStatusCode;
}
public async Task<bool> RespondToDefenseRequestAsync(int requestId, RespondDefenseRequestDto req) {
if (UseDemoFallback) return true;
var res = await _http.PutAsJsonAsync($"api/DefenseRequests/{requestId}/respond", req);
return res.IsSuccessStatusCode;
}
public async Task<List<DefenseRequestDto>> GetCaseDefenseRequestsAsync(int caseId) {
try { return await _http.GetFromJsonAsync<List<DefenseRequestDto>>($"api/Cases/{caseId}/defense-requests", _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<List<NotificationDto>> GetNotificationsAsync(int userId) {
if (UseDemoFallback) return new List<NotificationDto> { new NotificationDto { Id = 1, RecipientUserId = userId, Title = "¬γ© λΆ§ ", Message = "¬γ© Ά¤©ο ο ιιΆλ ομΆ", IsRead = false, CreatedAt = DateTime.Now } };
try { return await _http.GetFromJsonAsync<List<NotificationDto>>($"api/Notifications/user/{userId}", _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<bool> MarkNotificationAsReadAsync(int notificationId) {
if (UseDemoFallback) return true;
var res = await _http.PutAsync($"api/Notifications/{notificationId}/read", null);
return res.IsSuccessStatusCode;
}
public async Task<List<CaseSessionDto>> GetCaseSessionsAsync(int caseId) {
if (UseDemoFallback) return new List<CaseSessionDto> { new CaseSessionDto { Id = 1, CaseId = caseId, SessionNumber = 1, ScheduledAt = DateTime.Now, Notes = "ι¤ι«΅ ιεΆΆ¥ο΅", IsVerdictSession = false, IsCompleted = true } };
try { return await _http.GetFromJsonAsync<List<CaseSessionDto>>($"api/Cases/{caseId}/sessions", _jsonOptions) ?? new(); } catch { return new(); }
}
public async Task<NextSessionResponseDto?> ScheduleNextSessionAsync(int caseId, ScheduleNextSessionRequest req) {
if (UseDemoFallback) return new NextSessionResponseDto { CaseId = caseId, SessionNumber = 2, ScheduledAt = req.NextSessionDate, IsVerdictSession = req.IsVerdictSession, Message = "ΆκΆ ¤§νι΅ ι¤ι«΅  λ¤¥" };
var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/sessions/next", req);
if (!res.IsSuccessStatusCode) return null;
return await res.Content.ReadFromJsonAsync<NextSessionResponseDto>(_jsonOptions);
}
public async Task<List<CaseFileDto>> GetCommitteeCasesAsync(int judgeId) {
if (UseDemoFallback) return _demoCases.Where(c => c.Status == CaseStatus.UnderReview || c.Status == CaseStatus.Closed).ToList();
try { var all = await _http.GetFromJsonAsync<List<CaseFileDto>>("api/Cases", _jsonOptions) ?? new(); return all.Where(c => c.Status == CaseStatus.UnderReview || c.Status == CaseStatus.Closed).ToList(); } catch { return new(); }
}
public async Task<bool> SaveNotesAsync(int caseId, SaveJudgeNotesRequest req) {
if (UseDemoFallback) return true;
var res = await _http.PutAsJsonAsync($"api/Committee/cases/{caseId}/notes", req);
return res.IsSuccessStatusCode;
}
public async Task<bool> SubmitDecisionAsync(int caseId, SubmitFinalDecisionRequest req) {
if (UseDemoFallback) {
var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
if (c == null) return false;
c.Status = CaseStatus.Closed; c.VerdictText = req.VerdictText; c.DecidedAt = DateTime.Now; return true;
}
var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/verdict", req);
return res.IsSuccessStatusCode;
}
}
}
