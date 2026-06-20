using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Classes.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Classes.Commands;

public record CreateClassCommand(string Name, int AcademicYearId, int? Capacity) : IRequest<ClassDto>;
public record UpdateClassCommand(int Id, string Name, int AcademicYearId, int? Capacity) : IRequest<ClassDto>;
public record DeleteClassCommand(int Id) : IRequest;

public class CreateClassHandler : IRequestHandler<CreateClassCommand, ClassDto>
{
    private readonly IApplicationDbContext _db;
    public CreateClassHandler(IApplicationDbContext db) => _db = db;

    public async Task<ClassDto> Handle(CreateClassCommand r, CancellationToken ct)
    {
        var ay = await _db.AcademicYears.FindAsync([r.AcademicYearId], ct)
            ?? throw new NotFoundException(nameof(AcademicYear), r.AcademicYearId);
        var entity = new Class { Name = r.Name, AcademicYearId = r.AcademicYearId, Capacity = r.Capacity };
        _db.Classes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ClassDto(entity.Id, entity.Name, entity.AcademicYearId, ay.Name, entity.Capacity);
    }
}

public class UpdateClassHandler : IRequestHandler<UpdateClassCommand, ClassDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateClassHandler(IApplicationDbContext db) => _db = db;

    public async Task<ClassDto> Handle(UpdateClassCommand r, CancellationToken ct)
    {
        var entity = await _db.Classes.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Class), r.Id);
        var ay = await _db.AcademicYears.FindAsync([r.AcademicYearId], ct)
            ?? throw new NotFoundException(nameof(AcademicYear), r.AcademicYearId);
        entity.Name = r.Name; entity.AcademicYearId = r.AcademicYearId; entity.Capacity = r.Capacity;
        await _db.SaveChangesAsync(ct);
        return new ClassDto(entity.Id, entity.Name, entity.AcademicYearId, ay.Name, entity.Capacity);
    }
}

public class DeleteClassHandler : IRequestHandler<DeleteClassCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteClassHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteClassCommand r, CancellationToken ct)
    {
        var entity = await _db.Classes.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Class), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
