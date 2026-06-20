using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Student;

namespace SchoolMS.Domain.Entities.Academic;

public class Section : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int? Capacity { get; set; }

    public ICollection<StudentEntity> Students { get; set; } = new List<StudentEntity>();
}
