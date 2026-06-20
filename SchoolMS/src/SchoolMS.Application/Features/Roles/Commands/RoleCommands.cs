using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Exceptions;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Roles.DTOs;
using SchoolMS.Domain.Entities.Auth;

namespace SchoolMS.Application.Features.Roles.Commands;

public record CreateRoleCommand(CreateRoleRequest Request) : IRequest<RoleDto>;
public record UpdateRoleCommand(int Id, UpdateRoleRequest Request) : IRequest<RoleDto>;
public record AssignRoleCommand(int UserId, int RoleId) : IRequest;

public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    private readonly IApplicationDbContext _db;
    public CreateRoleHandler(IApplicationDbContext db) => _db = db;

    public async Task<RoleDto> Handle(CreateRoleCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var entity = new Role { Name = r.Name, Description = r.Description };
        _db.Roles.Add(entity);
        await _db.SaveChangesAsync(ct);

        foreach (var pid in r.PermissionIds)
            _db.RolePermissions.Add(new RolePermission { RoleId = entity.Id, PermissionId = pid });
        await _db.SaveChangesAsync(ct);

        var permissions = await _db.Permissions.Where(p => r.PermissionIds.Contains(p.Id)).Select(p => p.Name).ToListAsync(ct);
        return new RoleDto(entity.Id, entity.Name, entity.Description, entity.IsActive, permissions);
    }
}

public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, RoleDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateRoleHandler(IApplicationDbContext db) => _db = db;

    public async Task<RoleDto> Handle(UpdateRoleCommand cmd, CancellationToken ct)
    {
        var r = cmd.Request;
        var entity = await _db.Roles.FirstOrDefaultAsync(role => role.Id == cmd.Id, ct)
            ?? throw new NotFoundException(nameof(Role), cmd.Id);
        entity.Name = r.Name; entity.Description = r.Description; entity.IsActive = r.IsActive;

        var existing = await _db.RolePermissions.Where(rp => rp.RoleId == cmd.Id).ToListAsync(ct);
        foreach (var rp in existing) _db.RolePermissions.Remove(rp);
        foreach (var pid in r.PermissionIds)
            _db.RolePermissions.Add(new RolePermission { RoleId = entity.Id, PermissionId = pid });
        await _db.SaveChangesAsync(ct);

        var permissions = await _db.Permissions.Where(p => r.PermissionIds.Contains(p.Id)).Select(p => p.Name).ToListAsync(ct);
        return new RoleDto(entity.Id, entity.Name, entity.Description, entity.IsActive, permissions);
    }
}

public class AssignRoleHandler : IRequestHandler<AssignRoleCommand>
{
    private readonly IApplicationDbContext _db;
    public AssignRoleHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(AssignRoleCommand r, CancellationToken ct)
    {
        if (!await _db.UserRoles.AnyAsync(ur => ur.UserId == r.UserId && ur.RoleId == r.RoleId, ct))
        {
            _db.UserRoles.Add(new UserRole { UserId = r.UserId, RoleId = r.RoleId });
            await _db.SaveChangesAsync(ct);
        }
    }
}
