using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Attendance;

public class StudentAttendance : AuditableEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = null!;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}
