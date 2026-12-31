using System.Collections.Generic;
using CandidateManagement.DAL.Entities;

namespace CandidateManagement.DAL.Repositories;

public interface IJobRepository : IGenericRepository<Job>
{
    IReadOnlyList<Job> GetAllWithSkill();
    Job? GetByIdWithSkill(int jobId, bool trackChanges = false);
}
