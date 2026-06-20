using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Students.DTOs;
using SchoolMS.Domain.Entities.Student;

namespace SchoolMS.Application.Features.Students.Queries;

public record GetStudentsQuery(int PageNumber, int PageSize, string? Search, int? ClassId, int? SectionId, int? AcademicYearId) : IRequest<PagedResult<StudentListDto>>;
public record GetStudentByIdQuery(int Id) : IRequest<StudentDto>;

public class GetStudentsHandler : IRequestHandler<GetStudentsQuery, PagedResult<StudentListDto>>
{
    private readonly IApplicationDbContext _db;
    public GetStudentsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<StudentListDto>> Handle(GetStudentsQuery r, CancellationToken ct)
    {
        var query = _db.Students.Include(s => s.Class).Include(s => s.Section).Where(s => !s.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search))
            query = query.Where(s => s.FirstName.Contains(r.Search) || s.LastName.Contains(r.Search) || s.AdmissionNo.Contains(r.Search));
        if (r.ClassId.HasValue) query = query.Where(s => s.ClassId == r.ClassId);
        if (r.SectionId.HasValue) query = query.Where(s => s.SectionId == r.SectionId);
        if (r.AcademicYearId.HasValue) query = query.Where(s => s.AcademicYearId == r.AcademicYearId);

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(s => s.FirstName).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(s => new StudentListDto(s.Id, s.AdmissionNo, s.FullName, s.Gender.ToString(),
                s.Class.Name, s.Section.Name, s.Status.ToString(), s.PhotoUrl))
            .ToListAsync(ct);
        return new PagedResult<StudentListDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
{
    private readonly IApplicationDbContext _db;
    public GetStudentByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<StudentDto> Handle(GetStudentByIdQuery r, CancellationToken ct)
    {
        var s = await _db.Students
            .Include(s => s.Class).ThenInclude(c => c.AcademicYear)
            .Include(s => s.Section)
            .FirstOrDefaultAsync(s => s.Id == r.Id && !s.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(StudentEntity), r.Id);
        return new StudentDto(s.Id, s.AdmissionNo, s.AdmissionDate, s.FirstName, s.LastName, s.FullName,
            s.DateOfBirth, s.Gender.ToString(), s.Email, s.PhoneNumber, s.Address,
            s.GuardianName, s.GuardianPhone, s.GuardianRelation, s.Status.ToString(),
            s.ClassId, s.Class.Name, s.SectionId, s.Section.Name, s.AcademicYearId, s.Class.AcademicYear.Name, s.PhotoUrl);
    }
}
