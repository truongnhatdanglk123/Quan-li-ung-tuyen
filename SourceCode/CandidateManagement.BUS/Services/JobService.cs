using System;
using System.Collections.Generic;
using System.Linq;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.DAL.Entities;
using CandidateManagement.DAL.Repositories;

namespace CandidateManagement.BUS.Services;

public class JobService : IJobService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public JobService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public IReadOnlyList<JobDto> GetAllJobs()
    {
        using var uow = _uowFactory.Create();
        return uow.Jobs
            .GetAllWithSkill()
            .Select(MapToDto)
            .ToList();
    }

    public JobDto? GetJobById(int jobId)
    {
        using var uow = _uowFactory.Create();
        var job = uow.Jobs.GetByIdWithSkill(jobId);
        return job == null ? null : MapToDto(job);
    }

    public IReadOnlyList<CandidateDto> GetSuitableCandidatesForJob(int jobId)
    {
        using var uow = _uowFactory.Create();
        var job = uow.Jobs.GetByIdWithSkill(jobId);
        if (job == null)
        {
            return Array.Empty<CandidateDto>();
        }

        var matched = uow.Candidates.FindSuitableCandidates(
            job.RequiredSkillId,
            job.RequiredExperience,
            job.RequiredMaxSalary);

        return matched.Select(CandidateService.MapToDto).ToList();
    }

    public OperationResult<JobDto> SaveJob(JobSaveRequest request)
    {
        var title = (request.JobTitle ?? string.Empty).Trim();
        var description = string.IsNullOrWhiteSpace(request.JobDescription) ? null : request.JobDescription.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            return OperationResult<JobDto>.Fail("Vui lòng nhập tên vị trí ứng tuyển.");
        }

        if (title.Length > 100)
        {
            return OperationResult<JobDto>.Fail("Tên vị trí ứng tuyển không được vượt quá 100 ký tự.");
        }

        if (request.RequiredSkillId <= 0)
        {
            return OperationResult<JobDto>.Fail("Vui lòng chọn kỹ năng yêu cầu.");
        }

        if (request.RequiredExperience < 0)
        {
            return OperationResult<JobDto>.Fail("Số năm kinh nghiệm yêu cầu không được nhỏ hơn 0.");
        }

        if (request.RequiredMaxSalary <= 0)
        {
            return OperationResult<JobDto>.Fail("Mức lương tối đa phải lớn hơn 0.");
        }

        using var uow = _uowFactory.Create();
        try
        {
            uow.BeginTransaction();

            Job target;
            bool isNew;

            if (request.JobId.HasValue)
            {
                var existing = uow.Jobs.GetByIdWithSkill(request.JobId.Value, trackChanges: true);
                if (existing == null)
                {
                    uow.RollbackTransaction();
                    return OperationResult<JobDto>.Fail($"Không tìm thấy vị trí tuyển dụng có mã JobId = {request.JobId.Value}.");
                }

                existing.JobTitle = title;
                existing.JobDescription = description;
                existing.RequiredSkillId = request.RequiredSkillId;
                existing.RequiredExperience = request.RequiredExperience;
                existing.RequiredMaxSalary = request.RequiredMaxSalary;

                uow.SaveChanges();
                target = existing;
                isNew = false;
            }
            else
            {
                var job = new Job
                {
                    JobTitle = title,
                    JobDescription = description,
                    RequiredSkillId = request.RequiredSkillId,
                    RequiredExperience = request.RequiredExperience,
                    RequiredMaxSalary = request.RequiredMaxSalary
                };

                uow.Jobs.Add(job);
                uow.SaveChanges();
                target = job;
                isNew = true;
            }

            uow.CommitTransaction();

            var saved = uow.Jobs.GetByIdWithSkill(target.JobId);
            var dto = saved != null ? MapToDto(saved) : MapToDto(target);
            var msg = isNew
                ? $"Thêm mới vị trí '{dto.JobTitle}' thành công!"
                : $"Cập nhật vị trí '{dto.JobTitle}' thành công!";

            return OperationResult<JobDto>.Ok(dto, msg);
        }
        catch (Exception ex)
        {
            uow.RollbackTransaction();
            return OperationResult<JobDto>.Fail($"Lỗi khi lưu vị trí tuyển dụng: {ex.Message}");
        }
    }

    public OperationResult DeleteJob(int jobId)
    {
        using var uow = _uowFactory.Create();
        try
        {
            uow.BeginTransaction();

            var job = uow.Jobs.GetByIdWithSkill(jobId, trackChanges: true);
            if (job == null)
            {
                uow.RollbackTransaction();
                return OperationResult.Fail($"Không tìm thấy vị trí tuyển dụng có mã JobId = {jobId}.");
            }

            var title = job.JobTitle;
            uow.Jobs.Remove(job);
            uow.SaveChanges();
            uow.CommitTransaction();

            return OperationResult.Ok($"Đã xóa vị trí tuyển dụng '{title}'.");
        }
        catch (Exception ex)
        {
            uow.RollbackTransaction();
            return OperationResult.Fail($"Lỗi khi xóa vị trí tuyển dụng: {ex.Message}");
        }
    }

    private static JobDto MapToDto(Job entity)
    {
        return new JobDto
        {
            JobId = entity.JobId,
            JobTitle = entity.JobTitle,
            JobDescription = entity.JobDescription ?? string.Empty,
            RequiredSkillId = entity.RequiredSkillId,
            RequiredSkillName = entity.RequiredSkill?.SkillName ?? string.Empty,
            RequiredExperience = entity.RequiredExperience,
            RequiredMaxSalary = entity.RequiredMaxSalary
        };
    }
}
