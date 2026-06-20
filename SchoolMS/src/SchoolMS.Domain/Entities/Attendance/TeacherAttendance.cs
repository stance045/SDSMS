using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Teacher;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Attendance;

public class TeacherAttendance : AuditableEntity
{
    public int TeacherId { get; set; }
    public TeacherEntity Teacher { get; set; } = null!;
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}
