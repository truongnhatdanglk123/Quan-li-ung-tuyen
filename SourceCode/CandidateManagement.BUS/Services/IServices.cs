using System.Collections.Generic;
using CandidateManagement.BUS.DTOs;

namespace CandidateManagement.BUS.Services;

public interface ICandidateService
{
    IReadOnlyList<CandidateDto> GetAllCandidates();
    IReadOnlyList<CandidateDto> SearchCandidates(string keyword);
    CandidateDto? GetCandidateById(int cvNo);
    OperationResult<CandidateDto> SaveCandidate(CandidateSaveRequest request);
    OperationResult DeleteCandidate(int cvNo);
}

public interface ISkillService
{
    IReadOnlyList<SkillDto> GetAllSkills();
}

public interface IJobService
{
    IReadOnlyList<JobDto> GetAllJobs();
    JobDto? GetJobById(int jobId);
    IReadOnlyList<CandidateDto> GetSuitableCandidatesForJob(int jobId);
    OperationResult<JobDto> SaveJob(JobSaveRequest request);
    OperationResult DeleteJob(int jobId);
}

public interface IExportService
{
    OperationResult ExportSuitableCandidatesToExcel(string filePath, JobDto job, IReadOnlyList<CandidateDto> candidates);
    OperationResult ExportSuitableCandidatesToCsv(string filePath, JobDto job, IReadOnlyList<CandidateDto> candidates);
}
