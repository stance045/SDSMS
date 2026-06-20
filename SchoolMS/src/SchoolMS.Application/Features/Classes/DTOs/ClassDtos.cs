namespace SchoolMS.Application.Features.Classes.DTOs;

public record ClassDto(int Id, string Name, int AcademicYearId, string AcademicYearName, int? Capacity);
public record CreateClassRequest(string Name, int AcademicYearId, int? Capacity);
public record UpdateClassRequest(string Name, int AcademicYearId, int? Capacity);
