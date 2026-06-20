using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Roles.DTOs;

namespace SchoolMS.Application.Features.Roles.Queries;

public record GetRolesQuery : IRequest<List<RoleDto>>;
public record GetPermissionsQuery : IRequest<List<PermissionDto>>;

public class GetRolesHandler : IRequestHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _db;
    public GetRolesHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<RoleDto>> Handle(GetRolesQuery r, CancellationToken ct)
    {
        return await _db.Roles.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Select(r => new RoleDto(r.Id, r.Name, r.Description, r.IsActive,
                r.RolePermissions.Select(rp => rp.Permission.Name)))
            .ToListAsync(ct);
    }
}

public class GetPermissionsHandler : IRequestHandler<GetPermissionsQuery, List<PermissionDto>>
{
    private readonly IApplicationDbContext _db;
    public GetPermissionsHandler(IApplicationDbContext db) => _db = db;

    public async Task<List<PermissionDto>> Handle(GetPermissionsQuery r, CancellationToken ct)
    {
        return await _db.Permissions
            .Select(p => new PermissionDto(p.Id, p.Name, p.Module, p.Description))
            .ToListAsync(ct);
    }
}
