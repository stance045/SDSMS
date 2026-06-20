using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Examination.DTOs;
using SchoolMS.Domain.Entities.Examination;

namespace SchoolMS.Application.Features.Examination.Queries;

public record GetExamsQuery(int PageNumber, int PageSize, int? ClassId, int? AcademicYearId) : IRequest<PagedResult<ExamDto>>;
public record GetExamByIdQuery(int Id) : IRequest<ExamDto>;
public record GetExamSubjectsQuery(int ExamId) : IRequest<List<ExamSubjectDto>>;
public record GetStudentResultQuery(int ExamId, int StudentId) : IRequest<ResultDto>;

public class GetExamsHandler : IRequestHandler<GetExamsQuery, PagedResult<ExamDto>>
{
    private readonly IApplicationDbContext _db;
    public GetExamsHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<ExamDto>> Handle(GetExamsQuery r, CancellationToken ct)
    {
        var query = _db.Exams.Include(e => e.Class).Where(e => !e.IsDeleted);
        if (r.ClassId.HasValue) query = query.Where(e => e.ClassId == r.ClassId);
        if (r.AcademicYearId.HasValue) query = query.Where(e => e.AcademicYearId == r.AcademicYearId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(e => e.StartDate).Skip((r.PageNumber - 1) * r.PageSize).Take(r.PageSize)
            .Select(e => new ExamDto(e.Id, e.Name, e.Type.ToString(), e.ClassId, e.Class.Name, e.AcademicYearId, e.StartDate, e.EndDate, e.IsResultPublished))
            .ToListAsync(ct);
        return new PagedResult<ExamDto> { Items = items, TotalCount = total, PageNumber = r.PageNumber, PageSize = r.PageSize };
    }
}

public class GetExamSubjectsHandler : IRequestHandler<GetExamSubjectsQuery, List<ExamSubjectDto>>
{
    private readonly IApplicationDbContext _db;
    public GetExamSubjectsHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<ExamSubjectDto>> Handle(GetExamSubjectsQuery r, CancellationToken ct)
    {
        return await _db.ExamSubjects.Include(es => es.Subject)
            .Where(es => es.ExamId == r.ExamId)
            .Select(es => new ExamSubjectDto(es.Id, es.ExamId, es.SubjectId, es.Subject.Name, es.MaxMarks, es.PassMarks, es.ExamDate))
            .ToListAsync(ct);
    }
}

public class GetStudentResultHandler : IRequestHandler<GetStudentResultQuery, ResultDto>
{
    private readonly IApplicationDbContext _db;
    public GetStudentResultHandler(IApplicationDbContext db) => _db = db;

    public async Task<ResultDto> Handle(GetStudentResultQuery r, CancellationToken ct)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == r.StudentId, ct)
            ?? throw new NotFoundException("Student", r.StudentId);
        var examSubjects = await _db.ExamSubjects.Include(es => es.Subject)
            .Where(es => es.ExamId == r.ExamId).ToListAsync(ct);
        var marks = await _db.StudentMarks.Where(m => m.StudentId == r.StudentId
            && examSubjects.Select(es => es.Id).Contains(m.ExamSubjectId)).ToListAsync(ct);

        var subjectResults = examSubjects.Select(es =>
        {
            var mark = marks.FirstOrDefault(m => m.ExamSubjectId == es.Id);
            return new SubjectResult(es.Subject.Name,
                mark?.MarksObtained ?? 0, es.MaxMarks, es.PassMarks,
                mark != null && !mark.IsAbsent && mark.MarksObtained >= es.PassMarks,
                mark?.IsAbsent ?? false, mark?.Grade?.ToString());
        }).ToList();

        var totalObtained = subjectResults.Sum(s => s.MarksObtained);
        var totalMax = subjectResults.Sum(s => s.MaxMarks);
        var pct = totalMax > 0 ? Math.Round((double)totalObtained / (double)totalMax * 100, 2) : 0;
        var overall = pct switch { >= 90 => "A+", >= 80 => "A", >= 70 => "B+", >= 60 => "B", >= 50 => "C", >= 33 => "D", _ => "F" };

        return new ResultDto(student.FullName, student.AdmissionNo, subjectResults, totalObtained, totalMax, pct, overall);
    }
}
