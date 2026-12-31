namespace CandidateManagement.DAL.Entities;

public class Job
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string? JobDescription { get; set; }
    public int RequiredSkillId { get; set; }
    public int RequiredExperience { get; set; }
    public decimal RequiredMaxSalary { get; set; }

    public virtual Skill RequiredSkill { get; set; } = null!;
}
