using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Classes.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Classes.Queries;

public record GetClassesQuery(int PageNumber, int PageSize, string? Search, int? AcademicYearId) : IRequest<PagedResult<ClassDto>>;
public record GetClassByIdQuery(int Id) : IRequest<ClassDto>;

public class GetClassesHandler : IRequestHandler<GetClassesQuery, PagedResult<ClassDto>>
{
    private readonly IApplicationDbContext _db;
    public GetClassesHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<ClassDto>> Handle(GetClassesQuery r, CancellationToken ct)
    {
        var query = _db.Classes.Include(c => c.AcademicYear).Where(c => !c.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search)) query = query.Where(c => c.Name.Contains(r.Search));
        if (r.AcademicYearId.HasValue) query = query.Where(c => c.AcademicYearId == r.AcademicYearId);

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(c => c.Name)
            .Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(c => new ClassDto(c.Id, c.Name, c.AcademicYearId, c.AcademicYear.Name, c.Capacity))
            .ToListAsync(ct);
        return new PagedResult<ClassDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetClassByIdHandler : IRequestHandler<GetClassByIdQuery, ClassDto>
{
    private readonly IApplicationDbContext _db;
    public GetClassByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<ClassDto> Handle(GetClassByIdQuery r, CancellationToken ct)
    {
        var entity = await _db.Classes.Include(c => c.AcademicYear)
            .FirstOrDefaultAsync(c => c.Id == r.Id && !c.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(Class), r.Id);
        return new ClassDto(entity.Id, entity.Name, entity.AcademicYearId, entity.AcademicYear.Name, entity.Capacity);
    }
}
