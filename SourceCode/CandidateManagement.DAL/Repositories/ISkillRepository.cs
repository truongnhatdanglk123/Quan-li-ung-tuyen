using System.Collections.Generic;
using CandidateManagement.DAL.Entities;

namespace CandidateManagement.DAL.Repositories;

public interface ISkillRepository : IGenericRepository<Skill>
{
    IReadOnlyList<Skill> GetAllOrdered();
}
