using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;

namespace SchoolMS.Domain.Entities.Examination;

public class ExamSubject : BaseEntity
{
    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public decimal MaxMarks { get; set; }
    public decimal PassMarks { get; set; }
    public DateTime ExamDate { get; set; }

    public ICollection<StudentMark> StudentMarks { get; set; } = new List<StudentMark>();
}
