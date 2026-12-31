using System.Collections.Generic;
using System.Linq;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.DAL.Repositories;

namespace CandidateManagement.BUS.Services;

public class SkillService : ISkillService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public SkillService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public IReadOnlyList<SkillDto> GetAllSkills()
    {
        using var uow = _uowFactory.Create();
        return uow.Skills
            .GetAllOrdered()
            .Select(s => new SkillDto
            {
                SkillNo = s.SkillNo,
                SkillName = s.SkillName
            })
            .ToList();
    }
}
