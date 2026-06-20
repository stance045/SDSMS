using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Attendance.DTOs;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Attendance.Queries;

public record GetClassAttendanceQuery(int ClassId, int SectionId, DateOnly Date) : IRequest<List<AttendanceDto>>;
public record GetAttendanceReportQuery(int ClassId, DateOnly From, DateOnly To) : IRequest<List<AttendanceReportDto>>;

public class GetClassAttendanceHandler : IRequestHandler<GetClassAttendanceQuery, List<AttendanceDto>>
{
    private readonly IApplicationDbContext _db;
    public GetClassAttendanceHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<AttendanceDto>> Handle(GetClassAttendanceQuery r, CancellationToken ct)
    {
        return await _db.StudentAttendances
            .Include(a => a.Student)
            .Where(a => a.ClassId == r.ClassId && a.SectionId == r.SectionId && a.Date == r.Date)
            .Select(a => new AttendanceDto(a.Id, a.StudentId, a.Student.FullName,
                a.Student.AdmissionNo, a.Date, a.Status.ToString(), a.Remarks))
            .ToListAsync(ct);
    }
}

public class GetAttendanceReportHandler : IRequestHandler<GetAttendanceReportQuery, List<AttendanceReportDto>>
{
    private readonly IApplicationDbContext _db;
    public GetAttendanceReportHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<AttendanceReportDto>> Handle(GetAttendanceReportQuery r, CancellationToken ct)
    {
        var records = await _db.StudentAttendances
            .Include(a => a.Student)
            .Where(a => a.ClassId == r.ClassId && a.Date >= r.From && a.Date <= r.To)
            .ToListAsync(ct);

        return records.GroupBy(a => a.Student)
            .Select(g => new AttendanceReportDto(
                g.Key.FullName, g.Key.AdmissionNo,
                g.Count(a => a.Status == AttendanceStatus.Present),
                g.Count(a => a.Status == AttendanceStatus.Absent),
                g.Count(a => a.Status == AttendanceStatus.Late),
                g.Count(a => a.Status == AttendanceStatus.Leave),
                g.Count() == 0 ? 0 : Math.Round((double)g.Count(a => a.Status == AttendanceStatus.Present) / g.Count() * 100, 2)
            ))
            .OrderBy(r => r.StudentName)
            .ToList();
    }
}
