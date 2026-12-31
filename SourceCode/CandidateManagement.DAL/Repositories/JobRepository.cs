using System.Collections.Generic;
using System.Linq;
using CandidateManagement.DAL.Data;
using CandidateManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.DAL.Repositories;

public class JobRepository : GenericRepository<Job>, IJobRepository
{
    public JobRepository(CandidatesDbContext context) : base(context)
    {
    }

    public IReadOnlyList<Job> GetAllWithSkill()
    {
        return Context.Jobs
            .AsNoTracking()
            .Include(j => j.RequiredSkill)
            .OrderBy(j => j.JobId)
            .ToList();
    }

    public Job? GetByIdWithSkill(int jobId, bool trackChanges = false)
    {
        IQueryable<Job> query = Context.Jobs.Include(j => j.RequiredSkill);
        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefault(j => j.JobId == jobId);
    }
}
