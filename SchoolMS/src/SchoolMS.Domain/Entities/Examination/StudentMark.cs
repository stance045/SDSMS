using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Student;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Examination;

public class StudentMark : AuditableEntity
{
    public int ExamSubjectId { get; set; }
    public ExamSubject ExamSubject { get; set; } = null!;
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = null!;
    public decimal MarksObtained { get; set; }
    public bool IsAbsent { get; set; }
    public Grade? Grade { get; set; }
    public string? Remarks { get; set; }
}
