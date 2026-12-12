using System.Security.Cryptography;
using System.Text;
using CourtCase.API.Data;
using CourtCase.API.DTOs;
using CourtCase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CourtCase.API.Services;

public class AuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.UserCode) || string.IsNullOrWhiteSpace(request.Password))
        {
            return null;
        }

        string code = request.UserCode.Trim();
        string passwordHash = ComputeSha256Hash(request.Password);

        var lawyer = await _context.Lawyers
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LawyerCode == code);

        if (lawyer is not null && VerifyPassword(request.Password, lawyer.PasswordHash, passwordHash))
        {
            return new LoginResponseDto
            {
                UserId = lawyer.LawyerId,
                UserCode = lawyer.LawyerCode,
                FullName = lawyer.FullName,
                Role = UserRole.Lawyer,
                LawyerType = (int)lawyer.LawyerType,
                IsAvailable = lawyer.IsAvailable
            };
        }

        var judge = await _context.Judges
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.JudgeCode == code);

        if (judge is not null && VerifyPassword(request.Password, judge.PasswordHash, passwordHash))
        {
            return new LoginResponseDto
            {
                UserId = judge.JudgeId,
                UserCode = judge.JudgeCode,
                FullName = judge.FullName,
                Role = judge.IsGeneralJudge ? UserRole.GeneralJudge : UserRole.CommitteeJudge,
                SpecialtyCategoryId = judge.SpecialtyCategoryId,
                IsAvailable = judge.IsAvailable
            };
        }

        return null;
    }

    public static string ComputeSha256Hash(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifyPassword(string plainPassword, string storedHash, string sha256Hash)
    {
        if (string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        return string.Equals(storedHash, sha256Hash, StringComparison.OrdinalIgnoreCase)
            || string.Equals(storedHash, plainPassword, StringComparison.Ordinal);
    }
}