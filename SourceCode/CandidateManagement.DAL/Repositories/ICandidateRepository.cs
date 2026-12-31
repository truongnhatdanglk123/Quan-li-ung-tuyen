using System.Collections.Generic;
using CandidateManagement.DAL.Entities;

namespace CandidateManagement.DAL.Repositories;

public interface ICandidateRepository : IGenericRepository<Candidate>
{
    IReadOnlyList<Candidate> GetAllWithSkills();
    Candidate? GetByIdWithSkills(int cvNo, bool trackChanges = false);
    bool EmailExists(string emailAddress, int? excludeCvNo = null);
    IReadOnlyList<Candidate> FindSuitableCandidates(int requiredSkillId, int requiredExperience, decimal requiredMaxSalary);
    void ReplaceCandidateSkills(Candidate candidate, IEnumerable<int> skillIds);
}
