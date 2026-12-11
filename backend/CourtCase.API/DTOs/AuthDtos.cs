using CourtCase.API.Models;

namespace CourtCase.API.DTOs;

public class LoginRequestDto
{
    public string UserCode { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public int UserId { get; set; }
    public string UserCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public int? SpecialtyCategoryId { get; set; }
    public int? LawyerType { get; set; } // 1 = CourtLawyer, 2 = PrivateLawyer
    public bool IsAvailable { get; set; } = true;
}