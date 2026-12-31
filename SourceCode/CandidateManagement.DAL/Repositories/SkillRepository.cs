using System.Collections.Generic;
using System.Linq;
using CandidateManagement.DAL.Data;
using CandidateManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.DAL.Repositories;

public class SkillRepository : GenericRepository<Skill>, ISkillRepository
{
    public SkillRepository(CandidatesDbContext context) : base(context)
    {
    }

    public IReadOnlyList<Skill> GetAllOrdered()
    {
        return Context.Skills
            .AsNoTracking()
            .OrderBy(s => s.SkillNo)
            .ToList();
    }
}
