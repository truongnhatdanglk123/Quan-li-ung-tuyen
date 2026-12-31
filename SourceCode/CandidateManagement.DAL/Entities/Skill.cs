using System.Collections.Generic;

namespace CandidateManagement.DAL.Entities;

public class Skill
{
    public int SkillNo { get; set; }
    public string SkillName { get; set; } = string.Empty;

    public virtual ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
