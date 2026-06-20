using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Attendance.DTOs;

public record BulkAttendanceRequest(int ClassId, int SectionId, DateOnly Date, List<StudentAttendanceEntry> Entries);

public record StudentAttendanceEntry(int StudentId, AttendanceStatus Status, string? Remarks);

public record AttendanceDto(int Id, int StudentId, string StudentName, string AdmissionNo,
    DateOnly Date, string Status, string? Remarks);

public record AttendanceReportDto(string StudentName, string AdmissionNo,
    int PresentCount, int AbsentCount, int LateCount, int LeaveCount, double AttendancePercentage);

public record TeacherAttendanceDto(int Id, int TeacherId, string TeacherName, DateOnly Date, string Status, string? Remarks);
