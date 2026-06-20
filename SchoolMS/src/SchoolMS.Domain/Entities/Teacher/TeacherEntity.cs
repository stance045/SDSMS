using SchoolMS.Domain.Common;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Domain.Entities.Teacher;

public class TeacherEntity : SoftDeleteEntity
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime JoiningDate { get; set; }
    public string? Qualification { get; set; }
    public string? Specialization { get; set; }
    public bool IsActive { get; set; } = true;
    public string? PhotoUrl { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<TeacherSubject> TeacherSubjects { get; set; } = new List<TeacherSubject>();
}
