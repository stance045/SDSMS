namespace SchoolMS.Application.Features.Roles.DTOs;

public record RoleDto(int Id, string Name, string? Description, bool IsActive, IEnumerable<string> Permissions);
public record CreateRoleRequest(string Name, string? Description, IEnumerable<int> PermissionIds);
public record UpdateRoleRequest(string Name, string? Description, bool IsActive, IEnumerable<int> PermissionIds);
public record PermissionDto(int Id, string Name, string Module, string? Description);
public record AssignRoleRequest(int UserId, int RoleId);
