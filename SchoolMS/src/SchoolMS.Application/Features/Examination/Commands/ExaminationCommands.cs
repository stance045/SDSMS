using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Examination.DTOs;
using SchoolMS.Domain.Entities.Examination;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Examination.Commands;

public record CreateExamCommand(CreateExamRequest Request) : IRequest<ExamDto>;
public record UpdateExamCommand(int Id, UpdateExamRequest Request) : IRequest<ExamDto>;
public record DeleteExamCommand(int Id) : IRequest;
public record AddExamSubjectCommand(AddExamSubjectRequest Request) : IRequest<ExamSubjectDto>;
public record EnterMarksCommand(EnterMarksRequest Request) : IRequest;
public record PublishResultCommand(int ExamId) : IRequest;

public class CreateExamHandler : IRequestHandler<CreateExamCommand, ExamDto>
{
    private readonly IApplicationDbContext _db;
    public CreateExamHandler(IApplicationDbContext db) => _db = db;

    public async Task<ExamDto> Handle(CreateExamCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var cls = await _db.Classes.FindAsync([r.ClassId], ct) ?? throw new NotFoundException("Class", r.ClassId);
        var entity = new Exam { Name = r.Name, Type = r.Type, AcademicYearId = r.AcademicYearId, ClassId = r.ClassId, StartDate = r.StartDate, EndDate = r.EndDate };
        _db.Exams.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ExamDto(entity.Id, entity.Name, entity.Type.ToString(), entity.ClassId, cls.Name, entity.AcademicYearId, entity.StartDate, entity.EndDate, entity.IsResultPublished);
    }
}

public class AddExamSubjectHandler : IRequestHandler<AddExamSubjectCommand, ExamSubjectDto>
{
    private readonly IApplicationDbContext _db;
    public AddExamSubjectHandler(IApplicationDbContext db) => _db = db;

    public async Task<ExamSubjectDto> Handle(AddExamSubjectCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var subject = await _db.Subjects.FindAsync([r.SubjectId], ct) ?? throw new NotFoundException("Subject", r.SubjectId);
        var entity = new ExamSubject { ExamId = r.ExamId, SubjectId = r.SubjectId, MaxMarks = r.MaxMarks, PassMarks = r.PassMarks, ExamDate = r.ExamDate };
        _db.ExamSubjects.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ExamSubjectDto(entity.Id, entity.ExamId, entity.SubjectId, subject.Name, entity.MaxMarks, entity.PassMarks, entity.ExamDate);
    }
}

public class EnterMarksHandler : IRequestHandler<EnterMarksCommand>
{
    private readonly IApplicationDbContext _db;
    public EnterMarksHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(EnterMarksCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var existing = await _db.StudentMarks.Where(m => m.ExamSubjectId == r.ExamSubjectId).ToListAsync(ct);
        var examSubject = await _db.ExamSubjects.FindAsync([r.ExamSubjectId], ct) ?? throw new NotFoundException("ExamSubject", r.ExamSubjectId);

        foreach (var entry in r.Entries)
        {
            var mark = existing.FirstOrDefault(m => m.StudentId == entry.StudentId);
            var grade = CalculateGrade(entry.MarksObtained, examSubject.MaxMarks, entry.IsAbsent);
            if (mark != null)
            {
                mark.MarksObtained = entry.MarksObtained; mark.IsAbsent = entry.IsAbsent; mark.Grade = grade;
            }
            else
            {
                _db.StudentMarks.Add(new StudentMark
                {
                    ExamSubjectId = r.ExamSubjectId, StudentId = entry.StudentId,
                    MarksObtained = entry.MarksObtained, IsAbsent = entry.IsAbsent, Grade = grade
                });
            }
        }
        await _db.SaveChangesAsync(ct);
    }

    private static Grade? CalculateGrade(decimal marks, decimal max, bool isAbsent)
    {
        if (isAbsent) return null;
        var pct = (double)marks / (double)max * 100;
        return pct switch { >= 95 => Grade.APlus, >= 85 => Grade.A, >= 75 => Grade.BPlus, >= 65 => Grade.B, >= 55 => Grade.CPlus, >= 45 => Grade.C, >= 33 => Grade.D, _ => Grade.F };
    }
}

public class PublishResultHandler : IRequestHandler<PublishResultCommand>
{
    private readonly IApplicationDbContext _db;
    public PublishResultHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(PublishResultCommand r, CancellationToken ct)
    {
        var exam = await _db.Exams.FindAsync([r.ExamId], ct) ?? throw new NotFoundException(nameof(Exam), r.ExamId);
        exam.IsResultPublished = true;
        await _db.SaveChangesAsync(ct);
    }
}
