using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.AcademicYears.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.AcademicYears.Queries;

public record GetAcademicYearsQuery(int PageNumber, int PageSize, string? Search) : IRequest<PagedResult<AcademicYearDto>>;
public record GetAcademicYearByIdQuery(int Id) : IRequest<AcademicYearDto>;

public class GetAcademicYearsHandler : IRequestHandler<GetAcademicYearsQuery, PagedResult<AcademicYearDto>>
{
    private readonly IApplicationDbContext _db;
    public GetAcademicYearsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<AcademicYearDto>> Handle(GetAcademicYearsQuery r, CancellationToken ct)
    {
        var query = _db.AcademicYears.Where(a => !a.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search))
            query = query.Where(a => a.Name.Contains(r.Search));

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(a => a.StartDate)
            .Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(a => new AcademicYearDto(a.Id, a.Name, a.StartDate, a.EndDate, a.IsCurrent))
            .ToListAsync(ct);

        return new PagedResult<AcademicYearDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetAcademicYearByIdHandler : IRequestHandler<GetAcademicYearByIdQuery, AcademicYearDto>
{
    private readonly IApplicationDbContext _db;
    public GetAcademicYearByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<AcademicYearDto> Handle(GetAcademicYearByIdQuery r, CancellationToken ct)
    {
        var entity = await _db.AcademicYears.FirstOrDefaultAsync(a => a.Id == r.Id && !a.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(AcademicYear), r.Id);
        return new AcademicYearDto(entity.Id, entity.Name, entity.StartDate, entity.EndDate, entity.IsCurrent);
    }
}
