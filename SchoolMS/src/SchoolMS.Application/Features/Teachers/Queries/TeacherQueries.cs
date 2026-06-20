using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Teachers.DTOs;
using SchoolMS.Domain.Entities.Teacher;

namespace SchoolMS.Application.Features.Teachers.Queries;

public record GetTeachersQuery(int PageNumber, int PageSize, string? Search) : IRequest<PagedResult<TeacherListDto>>;
public record GetTeacherByIdQuery(int Id) : IRequest<TeacherDto>;

public class GetTeachersHandler : IRequestHandler<GetTeachersQuery, PagedResult<TeacherListDto>>
{
    private readonly IApplicationDbContext _db;
    public GetTeachersHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<TeacherListDto>> Handle(GetTeachersQuery r, CancellationToken ct)
    {
        var query = _db.Teachers.Where(t => !t.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search))
            query = query.Where(t => t.FirstName.Contains(r.Search) || t.LastName.Contains(r.Search) || t.Email.Contains(r.Search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(t => t.FirstName).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(t => new TeacherListDto(t.Id, t.EmployeeCode, t.FullName, t.Email, t.Gender.ToString(), t.IsActive))
            .ToListAsync(ct);
        return new PagedResult<TeacherListDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetTeacherByIdHandler : IRequestHandler<GetTeacherByIdQuery, TeacherDto>
{
    private readonly IApplicationDbContext _db;
    public GetTeacherByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<TeacherDto> Handle(GetTeacherByIdQuery r, CancellationToken ct)
    {
        var t = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == r.Id && !t.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(TeacherEntity), r.Id);
        return new TeacherDto(t.Id, t.EmployeeCode, t.FirstName, t.LastName, t.FullName,
            t.DateOfBirth, t.Gender.ToString(), t.Email, t.PhoneNumber, t.Address, t.JoiningDate,
            t.Qualification, t.Specialization, t.IsActive, t.PhotoUrl);
    }
}
