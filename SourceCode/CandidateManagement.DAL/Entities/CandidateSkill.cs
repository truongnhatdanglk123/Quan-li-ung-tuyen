namespace CandidateManagement.DAL.Entities;

public class CandidateSkill
{
    public int CVNo { get; set; }
    public int SkillNo { get; set; }

    public virtual Candidate Candidate { get; set; } = null!;
    public virtual Skill Skill { get; set; } = null!;
}
