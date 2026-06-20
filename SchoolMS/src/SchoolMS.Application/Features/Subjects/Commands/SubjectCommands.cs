using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Subjects.DTOs;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Application.Features.Subjects.Commands;

public record CreateSubjectCommand(string Name, string Code, string? Description, bool IsOptional) : IRequest<SubjectDto>;
public record UpdateSubjectCommand(int Id, string Name, string Code, string? Description, bool IsOptional) : IRequest<SubjectDto>;
public record DeleteSubjectCommand(int Id) : IRequest;

public class CreateSubjectHandler : IRequestHandler<CreateSubjectCommand, SubjectDto>
{
    private readonly IApplicationDbContext _db;
    public CreateSubjectHandler(IApplicationDbContext db) => _db = db;

    public async Task<SubjectDto> Handle(CreateSubjectCommand r, CancellationToken ct)
    {
        if (await _db.Subjects.AnyAsync(s => s.Code == r.Code && !s.IsDeleted, ct))
            throw new InvalidOperationException($"Subject code '{r.Code}' already exists.");
        var entity = new Subject { Name = r.Name, Code = r.Code, Description = r.Description, IsOptional = r.IsOptional };
        _db.Subjects.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new SubjectDto(entity.Id, entity.Name, entity.Code, entity.Description, entity.IsOptional);
    }
}

public class UpdateSubjectHandler : IRequestHandler<UpdateSubjectCommand, SubjectDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateSubjectHandler(IApplicationDbContext db) => _db = db;

    public async Task<SubjectDto> Handle(UpdateSubjectCommand r, CancellationToken ct)
    {
        var entity = await _db.Subjects.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Subject), r.Id);
        if (await _db.Subjects.AnyAsync(s => s.Code == r.Code && s.Id != r.Id && !s.IsDeleted, ct))
            throw new InvalidOperationException($"Subject code '{r.Code}' already exists.");
        entity.Name = r.Name; entity.Code = r.Code; entity.Description = r.Description; entity.IsOptional = r.IsOptional;
        await _db.SaveChangesAsync(ct);
        return new SubjectDto(entity.Id, entity.Name, entity.Code, entity.Description, entity.IsOptional);
    }
}

public class DeleteSubjectHandler : IRequestHandler<DeleteSubjectCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteSubjectHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteSubjectCommand r, CancellationToken ct)
    {
        var entity = await _db.Subjects.FindAsync([r.Id], ct)
            ?? throw new NotFoundException(nameof(Subject), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
