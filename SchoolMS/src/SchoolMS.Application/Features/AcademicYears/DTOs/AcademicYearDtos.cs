namespace SchoolMS.Application.Features.AcademicYears.DTOs;

public record AcademicYearDto(int Id, string Name, DateTime StartDate, DateTime EndDate, bool IsCurrent);

public record CreateAcademicYearRequest(string Name, DateTime StartDate, DateTime EndDate, bool IsCurrent);

public record UpdateAcademicYearRequest(string Name, DateTime StartDate, DateTime EndDate, bool IsCurrent);
