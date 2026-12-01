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
}