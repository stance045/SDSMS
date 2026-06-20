using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Attendance.DTOs;
using SchoolMS.Domain.Entities.Attendance;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Attendance.Commands;

public record BulkMarkAttendanceCommand(BulkAttendanceRequest Request) : IRequest;
public record MarkTeacherAttendanceCommand(int TeacherId, DateOnly Date, AttendanceStatus Status, string? Remarks) : IRequest;

public class BulkMarkAttendanceHandler : IRequestHandler<BulkMarkAttendanceCommand>
{
    private readonly IApplicationDbContext _db;
    public BulkMarkAttendanceHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(BulkMarkAttendanceCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var existing = await _db.StudentAttendances
            .Where(a => a.ClassId == r.ClassId && a.SectionId == r.SectionId && a.Date == r.Date)
            .ToListAsync(ct);

        foreach (var entry in r.Entries)
        {
            var record = existing.FirstOrDefault(a => a.StudentId == entry.StudentId);
            if (record != null)
            {
                record.Status = entry.Status; record.Remarks = entry.Remarks;
            }
            else
            {
                _db.StudentAttendances.Add(new StudentAttendance
                {
                    StudentId = entry.StudentId, ClassId = r.ClassId,
                    SectionId = r.SectionId, Date = r.Date,
                    Status = entry.Status, Remarks = entry.Remarks
                });
            }
        }
        await _db.SaveChangesAsync(ct);
    }
}

public class MarkTeacherAttendanceHandler : IRequestHandler<MarkTeacherAttendanceCommand>
{
    private readonly IApplicationDbContext _db;
    public MarkTeacherAttendanceHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(MarkTeacherAttendanceCommand r, CancellationToken ct)
    {
        var existing = await _db.TeacherAttendances
            .FirstOrDefaultAsync(a => a.TeacherId == r.TeacherId && a.Date == r.Date, ct);
        if (existing != null)
        {
            existing.Status = r.Status; existing.Remarks = r.Remarks;
        }
        else
        {
            _db.TeacherAttendances.Add(new TeacherAttendance
            {
                TeacherId = r.TeacherId, Date = r.Date, Status = r.Status, Remarks = r.Remarks
            });
        }
        await _db.SaveChangesAsync(ct);
    }
}
