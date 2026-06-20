namespace SchoolMS.Application.Features.Sections.DTOs;

public record SectionDto(int Id, string Name, int ClassId, string ClassName, int? Capacity);
public record CreateSectionRequest(string Name, int ClassId, int? Capacity);
public record UpdateSectionRequest(string Name, int ClassId, int? Capacity);
