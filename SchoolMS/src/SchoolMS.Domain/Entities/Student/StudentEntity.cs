using SchoolMS.Domain.Common;
using SchoolMS.Domain.Entities.Academic;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Student;

public class StudentEntity : SoftDeleteEntity
{
    public string AdmissionNo { get; set; } = string.Empty;
    public DateTime AdmissionDate { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? GuardianName { get; set; }
    public string? GuardianPhone { get; set; }
    public string? GuardianEmail { get; set; }
    public string? GuardianRelation { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public string? PhotoUrl { get; set; }

    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public int AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
}
