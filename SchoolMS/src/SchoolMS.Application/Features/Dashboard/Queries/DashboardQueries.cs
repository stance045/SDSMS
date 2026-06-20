using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Dashboard.Queries;

public record DashboardKpiDto(
    int TotalStudents, int TotalTeachers, int TotalClasses,
    double TodayAttendancePercent, decimal TotalFeeCollectedThisMonth,
    int ExamsThisMonth
);

public record GetDashboardKpiQuery : IRequest<DashboardKpiDto>;

public class GetDashboardKpiHandler : IRequestHandler<GetDashboardKpiQuery, DashboardKpiDto>
{
    private readonly IApplicationDbContext _db;
    public GetDashboardKpiHandler(IApplicationDbContext db) => _db = db;

    public async Task<DashboardKpiDto> Handle(GetDashboardKpiQuery r, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        var totalStudents = await _db.Students.CountAsync(s => !s.IsDeleted, ct);
        var totalTeachers = await _db.Teachers.CountAsync(t => !t.IsDeleted, ct);
        var totalClasses = await _db.Classes.CountAsync(c => !c.IsDeleted, ct);

        var todayAttendance = await _db.StudentAttendances.Where(a => a.Date == today).ToListAsync(ct);
        var attendancePct = todayAttendance.Count == 0 ? 0 :
            Math.Round((double)todayAttendance.Count(a => a.Status == AttendanceStatus.Present) / todayAttendance.Count * 100, 2);

        var feeCollected = await _db.FeePayments
            .Where(p => p.PaymentDate >= monthStart).SumAsync(p => p.AmountPaid, ct);

        var examsThisMonth = await _db.Exams
            .CountAsync(e => !e.IsDeleted && e.StartDate.Month == DateTime.UtcNow.Month && e.StartDate.Year == DateTime.UtcNow.Year, ct);

        return new DashboardKpiDto(totalStudents, totalTeachers, totalClasses, attendancePct, feeCollected, examsThisMonth);
    }
}
