using System.Collections.Generic;

namespace CandidateManagement.BUS.DTOs;

public class CandidateDto
{
    public int CVNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public int? WorkExperienceYear { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public List<int> SkillIds { get; set; } = new();
    public string SkillNamesDisplay { get; set; } = string.Empty;
}

public class CandidateSaveRequest
{
    public int? CVNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public int? WorkExperienceYear { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public List<int> SkillIds { get; set; } = new();
}
