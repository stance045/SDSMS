namespace SchoolMS.Application.Features.Subjects.DTOs;

public record SubjectDto(int Id, string Name, string Code, string? Description, bool IsOptional);
public record CreateSubjectRequest(string Name, string Code, string? Description, bool IsOptional);
public record UpdateSubjectRequest(string Name, string Code, string? Description, bool IsOptional);
