using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Sections.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Sections.Commands;

public record CreateSectionCommand(string Name, int ClassId, int? Capacity) : IRequest<SectionDto>;
public record UpdateSectionCommand(int Id, string Name, int ClassId, int? Capacity) : IRequest<SectionDto>;
public record DeleteSectionCommand(int Id) : IRequest;

public class CreateSectionHandler : IRequestHandler<CreateSectionCommand, SectionDto>
{
    private readonly IApplicationDbContext _db;
    public CreateSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task<SectionDto> Handle(CreateSectionCommand r, CancellationToken ct)
    {
        var cls = await _db.Classes.FindAsync([r.ClassId], ct)
            ?? throw new NotFoundException(nameof(Class), r.ClassId);
        var entity = new Section { Name = r.Name, ClassId = r.ClassId, Capacity = r.Capacity };
        _db.Sections.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new SectionDto(entity.Id, entity.Name, entity.ClassId, cls.Name, entity.Capacity);
    }
}

public class UpdateSectionHandler : IRequestHandler<UpdateSectionCommand, SectionDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task<SectionDto> Handle(UpdateSectionCommand r, CancellationToken ct)
    {
        var entity = await _db.Sections.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Section), r.Id);
        var cls = await _db.Classes.FindAsync([r.ClassId], ct)
            ?? throw new NotFoundException(nameof(Class), r.ClassId);
        entity.Name = r.Name; entity.ClassId = r.ClassId; entity.Capacity = r.Capacity;
        await _db.SaveChangesAsync(ct);
        return new SectionDto(entity.Id, entity.Name, entity.ClassId, cls.Name, entity.Capacity);
    }
}

public class DeleteSectionHandler : IRequestHandler<DeleteSectionCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteSectionCommand r, CancellationToken ct)
    {
        var entity = await _db.Sections.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Section), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
