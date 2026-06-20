using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Students.DTOs;

public record StudentDto(
    int Id, string AdmissionNo, DateTime AdmissionDate,
    string FirstName, string LastName, string FullName,
    DateTime DateOfBirth, string Gender, string? Email, string? PhoneNumber,
    string? Address, string? GuardianName, string? GuardianPhone,
    string? GuardianRelation, string Status,
    int ClassId, string ClassName, int SectionId, string SectionName,
    int AcademicYearId, string AcademicYearName, string? PhotoUrl
);

public record StudentListDto(
    int Id, string AdmissionNo, string FullName, string Gender,
    string ClassName, string SectionName, string Status, string? PhotoUrl
);

public record CreateStudentRequest(
    string AdmissionNo, DateTime AdmissionDate,
    string FirstName, string LastName,
    DateTime DateOfBirth, Gender Gender,
    string? Email, string? PhoneNumber, string? Address,
    string? GuardianName, string? GuardianPhone,
    string? GuardianEmail, string? GuardianRelation,
    int ClassId, int SectionId, int AcademicYearId
);

public record UpdateStudentRequest(
    string FirstName, string LastName,
    DateTime DateOfBirth, Gender Gender,
    string? Email, string? PhoneNumber, string? Address,
    string? GuardianName, string? GuardianPhone,
    string? GuardianEmail, string? GuardianRelation,
    StudentStatus Status, int ClassId, int SectionId, int AcademicYearId
);

public record PromoteStudentRequest(int[] StudentIds, int NewClassId, int NewSectionId, int NewAcademicYearId);
