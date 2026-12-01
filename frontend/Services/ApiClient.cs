using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using CourtCaseSystem.Frontend.Models;

namespace CourtCaseSystem.Frontend.Services
{
    public class ApiClient
    {
        public static bool UseDemoFallback { get; set; } = false;
        public static string ApiBaseUrl { get; set; } = "http://localhost:5062/";

        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly List<JudgeDto> _demoJudges = new()
        {
            new JudgeDto { JudgeId = 1, JudgeCode = "JDG-01", FullName = "JDG-01 (القاضي العام)", IsGeneralJudge = true },
            new JudgeDto { JudgeId = 2, JudgeCode = "JDG-02", FullName = "JDG-02 (عضو لجنة)" },
            new JudgeDto { JudgeId = 3, JudgeCode = "JDG-03", FullName = "JDG-03 (عضو لجنة)" },
            new JudgeDto { JudgeId = 4, JudgeCode = "JDG-04", FullName = "JDG-04 (عضو لجنة)" }
        };

        private static readonly List<CaseFileDto> _demoCases = new()
        {
            new CaseFileDto { CaseId = 1, CaseNumber = "CASE-2026-0001", LawyerId = 1, LawyerName = "101-SY-LW", CategoryId = 3, CategoryName = "قضايا مدنية وتجارية", Title = "دعوى مطالبة مالية تجارية", Description = "وقائع النزاع التجاري الأولى", Status = CaseStatus.Draft, CreatedAt = DateTime.Now.AddDays(-2) },
            new CaseFileDto { CaseId = 2, CaseNumber = "CASE-2026-0002", LawyerId = 1, LawyerName = "101-SY-LW", CategoryId = 4, CategoryName = "قضايا إدارية", Title = "طعن بقرار إداري", Description = "وقائع الطعن الإداري", Status = CaseStatus.SubmittedToCourt, CreatedAt = DateTime.Now.AddDays(-1) },
            new CaseFileDto { CaseId = 3, CaseNumber = "CASE-2026-0003", LawyerId = 1, LawyerName = "101-SY-LW", CategoryId = 1, CategoryName = "جنايات", Title = "قضية جنائية قيد النظر", Description = "ملف القضية المحالة للجنة", Status = CaseStatus.UnderReview, CreatedAt = DateTime.Now }
        };

        public ApiClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            _http = new HttpClient(handler)
            {
                BaseAddress = new Uri(ApiBaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<UserSessionDto?> LoginAsync(string userCode, string password)
        {
            if (UseDemoFallback)
            {
                string code = userCode.Trim().ToUpper();
                if (code == "101-SY-LW" || code == "LAWYER")
                    return new UserSessionDto { UserId = 1, UserCode = "101-SY-LW", FullName = "101-SY-LW", Role = UserRole.Lawyer };
                if (code == "JDG-01" || code == "JUDGE")
                    return new UserSessionDto { UserId = 1, UserCode = "JDG-01", FullName = "JDG-01", Role = UserRole.GeneralJudge };
                if (code.StartsWith("JDG-") || code == "COMMITTEE")
                    return new UserSessionDto { UserId = 2, UserCode = code, FullName = code, Role = UserRole.CommitteeJudge };
                return null;
            }

            try
            {
                var res = await _http.PostAsJsonAsync("api/Auth/login", new LoginRequest { UserCode = userCode, Password = password });
                if (!res.IsSuccessStatusCode) return null;
                return await res.Content.ReadFromJsonAsync<UserSessionDto>(_jsonOptions);
            }
            catch (HttpRequestException)
            {
                throw new Exception($"تعذر الاتصال بالخادم ({ApiBaseUrl}). تأكد أن مشروع CourtCase.API يعمل حالياً.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("انتهت مهلة الاتصال بالخادم.");
            }
        }

        public async Task<List<CaseFileDto>> GetLawyerCasesAsync(int lawyerId)
        {
            if (UseDemoFallback)
                return _demoCases.Where(c => c.LawyerId == lawyerId).ToList();

            try
            {
                return await _http.GetFromJsonAsync<List<CaseFileDto>>($"api/Cases?lawyerId={lawyerId}", _jsonOptions) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public async Task<CaseFileDto?> GetCaseDetailsAsync(int caseId)
        {
            if (UseDemoFallback)
                return _demoCases.FirstOrDefault(c => c.CaseId == caseId);

            try
            {
                return await _http.GetFromJsonAsync<CaseFileDto>($"api/Cases/{caseId}", _jsonOptions);
            }
            catch
            {
                return null;
            }
        }

        public async Task<CaseFileDto?> CreateCaseAsync(CreateCaseRequest req)
        {
            if (UseDemoFallback)
            {
                var item = new CaseFileDto
                {
                    CaseId = _demoCases.Count + 1,
                    CaseNumber = $"CASE-2026-{_demoCases.Count + 1:D4}",
                    LawyerId = req.LawyerId,
                    LawyerName = "101-SY-LW",
                    CategoryId = req.CategoryId,
                    Title = req.Title,
                    Description = req.Description,
                    Status = req.SubmitImmediately ? CaseStatus.SubmittedToCourt : CaseStatus.Draft,
                    CreatedAt = DateTime.Now
                };
                _demoCases.Add(item);
                return item;
            }

            var res = await _http.PostAsJsonAsync("api/Cases", req);
            return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<CaseFileDto>(_jsonOptions) : null;
        }

        public async Task<bool> UpdateCaseAsync(int caseId, UpdateCaseRequest req)
        {
            if (UseDemoFallback)
            {
                var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
                if (c == null || (c.Status != CaseStatus.Draft && c.Status != CaseStatus.SubmittedToCourt))
                    return false;
                c.CategoryId = req.CategoryId;
                c.Title = req.Title;
                c.Description = req.Description;
                c.Status = req.SubmitForReview ? CaseStatus.SubmittedToCourt : CaseStatus.Draft;
                return true;
            }

            var res = await _http.PutAsJsonAsync($"api/Cases/{caseId}", req);
            return res.IsSuccessStatusCode;
        }

        public async Task<List<CaseFileDto>> GetSubmittedCasesAsync()
        {
            if (UseDemoFallback)
                return _demoCases.Where(c => c.Status == CaseStatus.SubmittedToCourt).ToList();

            try
            {
                var all = await _http.GetFromJsonAsync<List<CaseFileDto>>("api/Cases", _jsonOptions) ?? new();
                return all.Where(c => c.Status == CaseStatus.SubmittedToCourt).ToList();
            }
            catch
            {
                return new();
            }
        }

        public async Task<List<JudgeDto>> GetJudgesAsync()
        {
            if (UseDemoFallback)
            {
                return _demoJudges.Select(j => new JudgeDto
                {
                    JudgeId = j.JudgeId,
                    JudgeCode = j.JudgeCode,
                    FullName = j.FullName,
                    IsGeneralJudge = j.IsGeneralJudge
                }).ToList();
            }

            try
            {
                return await _http.GetFromJsonAsync<List<JudgeDto>>("api/Committee/judges", _jsonOptions) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public async Task<bool> AssignCommitteeAsync(int caseId, ApproveAndAssignCommitteeRequest req)
        {
            if (UseDemoFallback)
            {
                var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
                if (c == null) return false;
                c.Status = CaseStatus.UnderReview;
                c.ApprovedAt = DateTime.Now;
                return true;
            }

            var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/assign", req);
            return res.IsSuccessStatusCode;
        }

        public async Task<List<CaseFileDto>> GetCommitteeCasesAsync(int judgeId)
        {
            if (UseDemoFallback)
                return _demoCases.Where(c => c.Status == CaseStatus.UnderReview || c.Status == CaseStatus.Closed).ToList();

            try
            {
                var all = await _http.GetFromJsonAsync<List<CaseFileDto>>("api/Cases", _jsonOptions) ?? new();
                return all.Where(c => c.Status == CaseStatus.UnderReview || c.Status == CaseStatus.Closed).ToList();
            }
            catch
            {
                return new();
            }
        }

        public async Task<bool> SaveNotesAsync(int caseId, SaveJudgeNotesRequest req)
        {
            if (UseDemoFallback) return true;

            var res = await _http.PutAsJsonAsync($"api/Committee/cases/{caseId}/notes", req);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> SubmitDecisionAsync(int caseId, SubmitFinalDecisionRequest req)
        {
            if (UseDemoFallback)
            {
                var c = _demoCases.FirstOrDefault(x => x.CaseId == caseId);
                if (c == null) return false;
                c.Status = CaseStatus.Closed;
                c.VerdictText = req.VerdictText;
                c.DecidedAt = DateTime.Now;
                return true;
            }

            var res = await _http.PostAsJsonAsync($"api/Committee/cases/{caseId}/verdict", req);
            return res.IsSuccessStatusCode;
        }
    }
}
