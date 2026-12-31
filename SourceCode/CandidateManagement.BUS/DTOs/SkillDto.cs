namespace CandidateManagement.BUS.DTOs;

public class SkillDto
{
    public int SkillNo { get; set; }
    public string SkillName { get; set; } = string.Empty;

    public override string ToString() => SkillName;
}
