using SchoolMS.Domain.Common;

namespace SchoolMS.Domain.Entities.Student;

public class StudentDocument : AuditableEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
}
