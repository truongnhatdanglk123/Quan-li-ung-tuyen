namespace CandidateManagement.BUS.DTOs;

public class JobDto
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public int RequiredSkillId { get; set; }
    public string RequiredSkillName { get; set; } = string.Empty;
    public int RequiredExperience { get; set; }
    public decimal RequiredMaxSalary { get; set; }

    public override string ToString() => JobTitle;
}

public class JobSaveRequest
{
    public int? JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string? JobDescription { get; set; }
    public int RequiredSkillId { get; set; }
    public int RequiredExperience { get; set; }
    public decimal RequiredMaxSalary { get; set; }
}
