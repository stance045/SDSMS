using SchoolMS.Domain.Common;

namespace SchoolMS.Domain.Entities.Academic;

public class AcademicYear : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }

    public ICollection<Class> Classes { get; set; } = new List<Class>();
}
