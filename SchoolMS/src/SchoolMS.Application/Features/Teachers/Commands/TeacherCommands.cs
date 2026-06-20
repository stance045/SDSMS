using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Teachers.DTOs;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Entities.Teacher;

namespace SchoolMS.Application.Features.Teachers.Commands;

public record CreateTeacherCommand(CreateTeacherRequest Request) : IRequest<TeacherDto>;
public record UpdateTeacherCommand(int Id, UpdateTeacherRequest Request) : IRequest<TeacherDto>;
public record DeleteTeacherCommand(int Id) : IRequest;
public record AssignSubjectCommand(int TeacherId, int SubjectId, int ClassId) : IRequest;

public class CreateTeacherHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
{
    private readonly IApplicationDbContext _db;
    public CreateTeacherHandler(IApplicationDbContext db) => _db = db;

    public async Task<TeacherDto> Handle(CreateTeacherCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        if (await _db.Teachers.AnyAsync(t => t.EmployeeCode == r.EmployeeCode && !t.IsDeleted, ct))
            throw new InvalidOperationException($"Employee code '{r.EmployeeCode}' already exists.");
        var entity = new TeacherEntity
        {
            EmployeeCode = r.EmployeeCode, FirstName = r.FirstName, LastName = r.LastName,
            DateOfBirth = r.DateOfBirth, Gender = r.Gender, Email = r.Email,
            PhoneNumber = r.PhoneNumber, Address = r.Address, JoiningDate = r.JoiningDate,
            Qualification = r.Qualification, Specialization = r.Specialization
        };
        _db.Teachers.Add(entity);
        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    private static TeacherDto Map(TeacherEntity t) => new(t.Id, t.EmployeeCode, t.FirstName, t.LastName, t.FullName,
        t.DateOfBirth, t.Gender.ToString(), t.Email, t.PhoneNumber, t.Address, t.JoiningDate,
        t.Qualification, t.Specialization, t.IsActive, t.PhotoUrl);
}

public class UpdateTeacherHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateTeacherHandler(IApplicationDbContext db) => _db = db;

    public async Task<TeacherDto> Handle(UpdateTeacherCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var entity = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == cmd.Id && !t.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(TeacherEntity), cmd.Id);
        entity.FirstName = r.FirstName; entity.LastName = r.LastName; entity.DateOfBirth = r.DateOfBirth;
        entity.Gender = r.Gender; entity.Email = r.Email; entity.PhoneNumber = r.PhoneNumber;
        entity.Address = r.Address; entity.JoiningDate = r.JoiningDate;
        entity.Qualification = r.Qualification; entity.Specialization = r.Specialization; entity.IsActive = r.IsActive;
        await _db.SaveChangesAsync(ct);
        return new TeacherDto(entity.Id, entity.EmployeeCode, entity.FirstName, entity.LastName, entity.FullName,
            entity.DateOfBirth, entity.Gender.ToString(), entity.Email, entity.PhoneNumber, entity.Address,
            entity.JoiningDate, entity.Qualification, entity.Specialization, entity.IsActive, entity.PhotoUrl);
    }
}

public class DeleteTeacherHandler : IRequestHandler<DeleteTeacherCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteTeacherHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteTeacherCommand r, CancellationToken ct)
    {
        var entity = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == r.Id && !t.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(TeacherEntity), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow; entity.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }
}

public class AssignSubjectHandler : IRequestHandler<AssignSubjectCommand>
{
    private readonly IApplicationDbContext _db;
    public AssignSubjectHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(AssignSubjectCommand r, CancellationToken ct)
    {
        if (!await _db.TeacherSubjects.AnyAsync(ts => ts.TeacherId == r.TeacherId && ts.SubjectId == r.SubjectId && ts.ClassId == r.ClassId, ct))
        {
            _db.TeacherSubjects.Add(new TeacherSubject { TeacherId = r.TeacherId, SubjectId = r.SubjectId, ClassId = r.ClassId });
            await _db.SaveChangesAsync(ct);
        }
    }
}
