using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.DAL.Entities;
using CandidateManagement.DAL.Repositories;

namespace CandidateManagement.BUS.Services;

public class CandidateService : ICandidateService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public CandidateService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public IReadOnlyList<CandidateDto> GetAllCandidates()
    {
        using var uow = _uowFactory.Create();
        var entities = uow.Candidates.GetAllWithSkills();
        return entities.Select(MapToDto).ToList();
    }

    public IReadOnlyList<CandidateDto> SearchCandidates(string keyword)
    {
        var all = GetAllCandidates();
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return all;
        }

        var normalized = keyword.Trim();
        return all.Where(c =>
            c.FullName.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            c.EmailAddress.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            c.SkillNamesDisplay.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            c.CVNo.ToString().Equals(normalized, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public CandidateDto? GetCandidateById(int cvNo)
    {
        using var uow = _uowFactory.Create();
        var entity = uow.Candidates.GetByIdWithSkills(cvNo);
        return entity == null ? null : MapToDto(entity);
    }

    public OperationResult<CandidateDto> SaveCandidate(CandidateSaveRequest request)
    {
        var fullName = (request.FullName ?? string.Empty).Trim();
        var email = (request.EmailAddress ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return OperationResult<CandidateDto>.Fail("Vui lòng nhập họ tên ứng viên.");
        }

        if (fullName.Length > 100)
        {
            return OperationResult<CandidateDto>.Fail("Họ tên ứng viên không được vượt quá 100 ký tự.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            return OperationResult<CandidateDto>.Fail("Vui lòng nhập địa chỉ email.");
        }

        if (email.Length > 100 || !IsValidEmail(email))
        {
            return OperationResult<CandidateDto>.Fail("Địa chỉ email không hợp lệ.");
        }

        if (request.WorkExperienceYear.HasValue && request.WorkExperienceYear.Value < 0)
        {
            return OperationResult<CandidateDto>.Fail("Số năm kinh nghiệm phải là số nguyên không âm.");
        }

        if (request.ExpectedSalary.HasValue && request.ExpectedSalary.Value < 0)
        {
            return OperationResult<CandidateDto>.Fail("Mức lương mong muốn phải là số không âm.");
        }

        using var uow = _uowFactory.Create();
        if (uow.Candidates.EmailExists(email, request.CVNo))
        {
            return OperationResult<CandidateDto>.Fail("Địa chỉ email đã tồn tại cho một ứng viên khác.");
        }

        try
        {
            uow.BeginTransaction();

            Candidate target;
            bool isNew;

            if (request.CVNo.HasValue)
            {
                var existing = uow.Candidates.GetByIdWithSkills(request.CVNo.Value, trackChanges: true);
                if (existing == null)
                {
                    uow.RollbackTransaction();
                    return OperationResult<CandidateDto>.Fail($"Không tìm thấy ứng viên có mã CVNo = {request.CVNo.Value}.");
                }

                existing.FullName = fullName;
                existing.EmailAddress = email;
                existing.WorkExperienceYear = request.WorkExperienceYear;
                existing.ExpectedSalary = request.ExpectedSalary;

                uow.Candidates.ReplaceCandidateSkills(existing, request.SkillIds);
                uow.SaveChanges();
                target = existing;
                isNew = false;
            }
            else
            {
                var candidate = new Candidate
                {
                    FullName = fullName,
                    EmailAddress = email,
                    WorkExperienceYear = request.WorkExperienceYear,
                    ExpectedSalary = request.ExpectedSalary
                };

                uow.Candidates.Add(candidate);
                uow.SaveChanges();

                if (request.SkillIds.Count > 0)
                {
                    uow.Candidates.ReplaceCandidateSkills(candidate, request.SkillIds);
                    uow.SaveChanges();
                }

                target = candidate;
                isNew = true;
            }

            uow.CommitTransaction();

            var saved = uow.Candidates.GetByIdWithSkills(target.CVNo);
            var dto = saved != null ? MapToDto(saved) : MapToDto(target);
            var message = isNew
                ? $"Thêm mới ứng viên '{dto.FullName}' (CVNo = {dto.CVNo}) thành công!"
                : $"Cập nhật thông tin ứng viên '{dto.FullName}' (CVNo = {dto.CVNo}) thành công!";

            return OperationResult<CandidateDto>.Ok(dto, message);
        }
        catch (Exception ex)
        {
            uow.RollbackTransaction();
            return OperationResult<CandidateDto>.Fail($"Lỗi khi lưu thông tin ứng viên: {ex.Message}");
        }
    }

    public OperationResult DeleteCandidate(int cvNo)
    {
        using var uow = _uowFactory.Create();
        try
        {
            uow.BeginTransaction();

            var candidate = uow.Candidates.GetByIdWithSkills(cvNo, trackChanges: true);
            if (candidate == null)
            {
                uow.RollbackTransaction();
                return OperationResult.Fail($"Không tìm thấy ứng viên có mã CVNo = {cvNo}.");
            }

            var name = candidate.FullName;
            uow.Candidates.Remove(candidate);
            uow.SaveChanges();
            uow.CommitTransaction();

            return OperationResult.Ok($"Đã xóa hồ sơ ứng viên '{name}' (CVNo = {cvNo}).");
        }
        catch (Exception ex)
        {
            uow.RollbackTransaction();
            return OperationResult.Fail($"Lỗi khi xóa ứng viên: {ex.Message}");
        }
    }

    internal static CandidateDto MapToDto(Candidate entity)
    {
        var orderedSkills = entity.CandidateSkills
            .OrderBy(cs => cs.SkillNo)
            .ToList();

        return new CandidateDto
        {
            CVNo = entity.CVNo,
            FullName = entity.FullName,
            EmailAddress = entity.EmailAddress,
            WorkExperienceYear = entity.WorkExperienceYear,
            ExpectedSalary = entity.ExpectedSalary,
            SkillIds = orderedSkills.Select(cs => cs.SkillNo).ToList(),
            SkillNamesDisplay = string.Join(", ", orderedSkills
                .Where(cs => cs.Skill != null)
                .Select(cs => cs.Skill.SkillName))
        };
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email && email.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}
