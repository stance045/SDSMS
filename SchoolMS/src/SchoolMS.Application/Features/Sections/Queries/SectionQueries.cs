using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Sections.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Sections.Queries;

public record GetSectionsQuery(int PageNumber, int PageSize, string? Search, int? ClassId) : IRequest<PagedResult<SectionDto>>;
public record GetSectionByIdQuery(int Id) : IRequest<SectionDto>;

public class GetSectionsHandler : IRequestHandler<GetSectionsQuery, PagedResult<SectionDto>>
{
    private readonly IApplicationDbContext _db;
    public GetSectionsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<SectionDto>> Handle(GetSectionsQuery r, CancellationToken ct)
    {
        var query = _db.Sections.Include(s => s.Class).Where(s => !s.IsDeleted);
        if (!string.IsNullOrWhiteSpace(r.Search)) query = query.Where(s => s.Name.Contains(r.Search));
        if (r.ClassId.HasValue) query = query.Where(s => s.ClassId == r.ClassId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(s => s.Name).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(s => new SectionDto(s.Id, s.Name, s.ClassId, s.Class.Name, s.Capacity)).ToListAsync(ct);
        return new PagedResult<SectionDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetSectionByIdHandler : IRequestHandler<GetSectionByIdQuery, SectionDto>
{
    private readonly IApplicationDbContext _db;
    public GetSectionByIdHandler(IApplicationDbContext db) => _db = db;

    public async Task<SectionDto> Handle(GetSectionByIdQuery r, CancellationToken ct)
    {
        var entity = await _db.Sections.Include(s => s.Class).FirstOrDefaultAsync(s => s.Id == r.Id && !s.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(Section), r.Id);
        return new SectionDto(entity.Id, entity.Name, entity.ClassId, entity.Class.Name, entity.Capacity);
    }
}
