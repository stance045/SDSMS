using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Examination;

public class Exam : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public ExamType Type { get; set; }
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsResultPublished { get; set; }

    public ICollection<ExamSubject> ExamSubjects { get; set; } = new List<ExamSubject>();
}
