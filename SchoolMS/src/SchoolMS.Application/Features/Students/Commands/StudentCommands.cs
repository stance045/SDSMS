using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Students.DTOs;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Students.Commands;

public record CreateStudentCommand(CreateStudentRequest Request) : IRequest<StudentDto>;
public record UpdateStudentCommand(int Id, UpdateStudentRequest Request) : IRequest<StudentDto>;
public record DeleteStudentCommand(int Id) : IRequest;
public record PromoteStudentsCommand(PromoteStudentRequest Request) : IRequest;

public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, StudentDto>
{
    private readonly IApplicationDbContext _db;
    public CreateStudentHandler(IApplicationDbContext db) => _db = db;

    public async Task<StudentDto> Handle(CreateStudentCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        if (await _db.Students.AnyAsync(s => s.AdmissionNo == r.AdmissionNo && !s.IsDeleted, ct))
            throw new InvalidOperationException($"Admission number '{r.AdmissionNo}' already exists.");

        var cls = await _db.Classes.Include(c => c.AcademicYear).FirstOrDefaultAsync(c => c.Id == r.ClassId, ct)
            ?? throw new NotFoundException(nameof(Class), r.ClassId);
        var section = await _db.Sections.FindAsync([r.SectionId], ct)
            ?? throw new NotFoundException(nameof(Section), r.SectionId);

        var entity = new StudentEntity
        {
            AdmissionNo = r.AdmissionNo, AdmissionDate = r.AdmissionDate,
            FirstName = r.FirstName, LastName = r.LastName,
            DateOfBirth = r.DateOfBirth, Gender = r.Gender,
            Email = r.Email, PhoneNumber = r.PhoneNumber, Address = r.Address,
            GuardianName = r.GuardianName, GuardianPhone = r.GuardianPhone,
            GuardianEmail = r.GuardianEmail, GuardianRelation = r.GuardianRelation,
            ClassId = r.ClassId, SectionId = r.SectionId, AcademicYearId = r.AcademicYearId
        };
        _db.Students.Add(entity);
        await _db.SaveChangesAsync(ct);
        return MapToDto(entity, cls.Name, section.Name, cls.AcademicYear.Name);
    }

    private static StudentDto MapToDto(StudentEntity s, string className, string sectionName, string academicYearName) =>
        new(s.Id, s.AdmissionNo, s.AdmissionDate, s.FirstName, s.LastName, s.FullName,
            s.DateOfBirth, s.Gender.ToString(), s.Email, s.PhoneNumber, s.Address,
            s.GuardianName, s.GuardianPhone, s.GuardianRelation, s.Status.ToString(),
            s.ClassId, className, s.SectionId, sectionName, s.AcademicYearId, academicYearName, s.PhotoUrl);
}

public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateStudentHandler(IApplicationDbContext db) => _db = db;

    public async Task<StudentDto> Handle(UpdateStudentCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var entity = await _db.Students.FirstOrDefaultAsync(s => s.Id == cmd.Id && !s.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(StudentEntity), cmd.Id);
        var cls = await _db.Classes.Include(c => c.AcademicYear).FirstOrDefaultAsync(c => c.Id == r.ClassId, ct)
            ?? throw new NotFoundException(nameof(Class), r.ClassId);
        var section = await _db.Sections.FindAsync([r.SectionId], ct)
            ?? throw new NotFoundException(nameof(Section), r.SectionId);

        entity.FirstName = r.FirstName; entity.LastName = r.LastName;
        entity.DateOfBirth = r.DateOfBirth; entity.Gender = r.Gender;
        entity.Email = r.Email; entity.PhoneNumber = r.PhoneNumber; entity.Address = r.Address;
        entity.GuardianName = r.GuardianName; entity.GuardianPhone = r.GuardianPhone;
        entity.GuardianEmail = r.GuardianEmail; entity.GuardianRelation = r.GuardianRelation;
        entity.Status = r.Status; entity.ClassId = r.ClassId;
        entity.SectionId = r.SectionId; entity.AcademicYearId = r.AcademicYearId;
        await _db.SaveChangesAsync(ct);
        return new StudentDto(entity.Id, entity.AdmissionNo, entity.AdmissionDate,
            entity.FirstName, entity.LastName, entity.FullName, entity.DateOfBirth,
            entity.Gender.ToString(), entity.Email, entity.PhoneNumber, entity.Address,
            entity.GuardianName, entity.GuardianPhone, entity.GuardianRelation, entity.Status.ToString(),
            entity.ClassId, cls.Name, entity.SectionId, section.Name, entity.AcademicYearId, cls.AcademicYear.Name, entity.PhotoUrl);
    }
}

public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand>
{
    private readonly IApplicationDbContext _db;
    public DeleteStudentHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(DeleteStudentCommand r, CancellationToken ct)
    {
        var entity = await _db.Students.FirstOrDefaultAsync(s => s.Id == r.Id && !s.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(StudentEntity), r.Id);
        entity.IsDeleted = true; entity.DeletedAt = DateTime.UtcNow; entity.Status = StudentStatus.Inactive;
        await _db.SaveChangesAsync(ct);
    }
}

public class PromoteStudentsHandler : IRequestHandler<PromoteStudentsCommand>
{
    private readonly IApplicationDbContext _db;
    public PromoteStudentsHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(PromoteStudentsCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var students = await _db.Students.Where(s => r.StudentIds.Contains(s.Id) && !s.IsDeleted).ToListAsync(ct);
        foreach (var s in students)
        {
            s.ClassId = r.NewClassId; s.SectionId = r.NewSectionId; s.AcademicYearId = r.NewAcademicYearId;
        }
        await _db.SaveChangesAsync(ct);
    }
}
