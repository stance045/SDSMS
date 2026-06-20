using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Domain.Entities.Teacher;

public class TeacherSubject
{
    public int TeacherId { get; set; }
    public TeacherEntity Teacher { get; set; } = null!;
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
}
