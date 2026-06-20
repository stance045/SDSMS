using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Subjects.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Subjects.Queries;

public record GetSubjectsQuery(int PageNumber, int PageSize, string? Search) : IRequest<PagedResult<SubjectDto>>;
public record GetSubjectByIdQuery(int Id) : IRequest<SubjectDto>;

public class GetSubjectsHandler : IRequestHandler<GetSubjectsQuery, PagedResult<SubjectDto>>
{
    private readonly IApplicationDbContext _db;
    public GetSubjectsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<SubjectDto>> Handle(GetSubjectsQuery r, CancellationToken ct)
    {
        var query = _db.Subjects.Where(s => !s.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search)) query = query.Where(s => s.Name.Contains(r.Search) || s.Code.Contains(r.Search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(s => s.Name).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(s => new SubjectDto(s.Id, s.Name, s.Code, s.Description, s.IsOptional)).ToListAsync(ct);
        return new PagedResult<SubjectDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetSubjectByIdHandler : IRequestHandler<GetSubjectByIdQuery, SubjectDto>
{
    private readonly IApplicationDbContext _db;
    public GetSubjectByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<SubjectDto> Handle(GetSubjectByIdQuery r, CancellationToken ct)
    {
        var entity = await _db.Subjects.FirstOrDefaultAsync(s => s.Id == r.Id && !s.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(Subject), r.Id);
        return new SubjectDto(entity.Id, entity.Name, entity.Code, entity.Description, entity.IsOptional);
    }
}
