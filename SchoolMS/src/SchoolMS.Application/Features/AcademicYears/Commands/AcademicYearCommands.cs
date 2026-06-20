using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.AcademicYears.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.AcademicYears.Commands;

public record CreateAcademicYearCommand(string Name, DateTime StartDate, DateTime EndDate, bool IsCurrent) : IRequest<AcademicYearDto>;
public record UpdateAcademicYearCommand(int Id, string Name, DateTime StartDate, DateTime EndDate, bool IsCurrent) : IRequest<AcademicYearDto>;
public record DeleteAcademicYearCommand(int Id) : IRequest;

public class CreateAcademicYearHandler : IRequestHandler<CreateAcademicYearCommand, AcademicYearDto>
{
    private readonly IApplicationDbContext _db;
    public CreateAcademicYearHandler(IApplicationDbContext db) => _db = db;

    public async Task<AcademicYearDto> Handle(CreateAcademicYearCommand r, CancellationToken ct)
    {
        if (r.IsCurrent)
        {
            var current = await _db.AcademicYears.FirstOrDefaultAsync(a => a.IsCurrent, ct);
            if (current != null) current.IsCurrent = false;
        }

        var entity = new AcademicYear { Name = r.Name, StartDate = r.StartDate, EndDate = r.EndDate, IsCurrent = r.IsCurrent };
        _db.AcademicYears.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new AcademicYearDto(entity.Id, entity.Name, entity.StartDate, entity.EndDate, entity.IsCurrent);
    }
}

public class UpdateAcademicYearHandler : IRequestHandler<UpdateAcademicYearCommand, AcademicYearDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateAcademicYearHandler(IApplicationDbContext db) => _db = db;

    public async Task<AcademicYearDto> Handle(UpdateAcademicYearCommand r, CancellationToken ct)
    {
        var entity = await _db.AcademicYears.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(AcademicYear), r.Id);

        if (r.IsCurrent && !entity.IsCurrent)
        {
            var current = await _db.AcademicYears.FirstOrDefaultAsync(a => a.IsCurrent && a.Id != r.Id, ct);
            if (current != null) current.IsCurrent = false;
        }

        entity.Name = r.Name; entity.StartDate = r.StartDate; entity.EndDate = r.EndDate; entity.IsCurrent = r.IsCurrent;
        await _db.SaveChangesAsync(ct);
        return new AcademicYearDto(entity.Id, entity.Name, entity.StartDate, entity.EndDate, entity.IsCurrent);
    }
}

public class DeleteAcademicYearHandler : IRequestHandler<DeleteAcademicYearCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteAcademicYearHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteAcademicYearCommand r, CancellationToken ct)
    {
        var entity = await _db.AcademicYears.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(AcademicYear), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
