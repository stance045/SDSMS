using SchoolMS.Domain.Enums;

namespace SchoolMS.Application.Features.Teachers.DTOs;

public record TeacherDto(
    int Id, string EmployeeCode, string FirstName, string LastName, string FullName,
    DateTime DateOfBirth, string Gender, string Email, string? PhoneNumber,
    string? Address, DateTime JoiningDate, string? Qualification, string? Specialization,
    bool IsActive, string? PhotoUrl
);

public record TeacherListDto(int Id, string EmployeeCode, string FullName, string Email, string Gender, bool IsActive);

public record CreateTeacherRequest(
    string EmployeeCode, string FirstName, string LastName,
    DateTime DateOfBirth, Gender Gender, string Email,
    string? PhoneNumber, string? Address, DateTime JoiningDate,
    string? Qualification, string? Specialization
);

public record UpdateTeacherRequest(
    string FirstName, string LastName, DateTime DateOfBirth, Gender Gender, string Email,
    string? PhoneNumber, string? Address, DateTime JoiningDate,
    string? Qualification, string? Specialization, bool IsActive
);

public record AssignSubjectRequest(int TeacherId, int SubjectId, int ClassId);
