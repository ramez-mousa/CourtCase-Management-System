namespace CourtCase.API.Models;

public class Lawyer
{
    public int LawyerId { get; set; }
    public string LawyerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<CaseFile> Cases { get; set; } = new List<CaseFile>();
}