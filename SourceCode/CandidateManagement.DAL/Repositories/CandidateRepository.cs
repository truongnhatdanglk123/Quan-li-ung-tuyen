using System.Collections.Generic;
using System.Linq;
using CandidateManagement.DAL.Data;
using CandidateManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.DAL.Repositories;

public class CandidateRepository : GenericRepository<Candidate>, ICandidateRepository
{
    public CandidateRepository(CandidatesDbContext context) : base(context)
    {
    }

    public IReadOnlyList<Candidate> GetAllWithSkills()
    {
        return Context.Candidates
            .AsNoTracking()
            .Include(c => c.CandidateSkills)
                .ThenInclude(cs => cs.Skill)
            .OrderBy(c => c.CVNo)
            .ToList();
    }

    public Candidate? GetByIdWithSkills(int cvNo, bool trackChanges = false)
    {
        IQueryable<Candidate> query = Context.Candidates
            .Include(c => c.CandidateSkills)
                .ThenInclude(cs => cs.Skill);

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefault(c => c.CVNo == cvNo);
    }

    public bool EmailExists(string emailAddress, int? excludeCvNo = null)
    {
        var normalized = emailAddress.Trim().ToLower();
        return Context.Candidates
            .AsNoTracking()
            .Any(c => c.EmailAddress.ToLower() == normalized && (!excludeCvNo.HasValue || c.CVNo != excludeCvNo.Value));
    }

    public IReadOnlyList<Candidate> FindSuitableCandidates(int requiredSkillId, int requiredExperience, decimal requiredMaxSalary)
    {
        return Context.Candidates
            .AsNoTracking()
            .Include(c => c.CandidateSkills)
                .ThenInclude(cs => cs.Skill)
            .Where(c =>
                c.WorkExperienceYear.HasValue &&
                c.WorkExperienceYear.Value >= requiredExperience &&
                c.ExpectedSalary.HasValue &&
                c.ExpectedSalary.Value <= requiredMaxSalary &&
                c.CandidateSkills.Any(cs => cs.SkillNo == requiredSkillId))
            .OrderBy(c => c.CVNo)
            .ToList();
    }

    public void ReplaceCandidateSkills(Candidate candidate, IEnumerable<int> skillIds)
    {
        var desiredSet = skillIds.Distinct().ToHashSet();

        var existingLinks = Context.CandidateSkills
            .Where(cs => cs.CVNo == candidate.CVNo)
            .ToList();

        var toRemove = existingLinks
            .Where(cs => !desiredSet.Contains(cs.SkillNo))
            .ToList();

        if (toRemove.Count > 0)
        {
            Context.CandidateSkills.RemoveRange(toRemove);
        }

        var existingSkillIds = existingLinks.Select(cs => cs.SkillNo).ToHashSet();
        foreach (var skillId in desiredSet)
        {
            if (!existingSkillIds.Contains(skillId))
            {
                candidate.CandidateSkills.Add(new CandidateSkill
                {
                    Candidate = candidate,
                    CVNo = candidate.CVNo,
                    SkillNo = skillId
                });
            }
        }
    }
}
