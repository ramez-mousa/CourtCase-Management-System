namespace CourtCase.API.Models;

public class CrimeCategory
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<CaseFile> Cases { get; set; } = new List<CaseFile>();
}