using System.Collections.Generic;

namespace CandidateManagement.DAL.Entities;

public class Candidate
{
    public int CVNo { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public int? WorkExperienceYear { get; set; }
    public decimal? ExpectedSalary { get; set; }

    public virtual ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
}
