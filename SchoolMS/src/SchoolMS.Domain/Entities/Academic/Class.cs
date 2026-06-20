using SchoolMS.Domain.Common;

namespace SchoolMS.Domain.Entities.Academic;

public class Class : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public int? Capacity { get; set; }

    public ICollection<Section> Sections { get; set; } = new List<Section>();
    public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();
}
