using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Roles.Commands;
using SchoolMS.Application.Features.Roles.DTOs;
using SchoolMS.Application.Features.Roles.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;
    public RolesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> Get()
        => Ok(ApiResponse<List<RoleDto>>.Ok(await _mediator.Send(new GetRolesQuery())));

    [HttpGet("permissions")]
    public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetPermissions()
        => Ok(ApiResponse<List<PermissionDto>>.Ok(await _mediator.Send(new GetPermissionsQuery())));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Create([FromBody] CreateRoleRequest request)
        => Ok(ApiResponse<RoleDto>.Ok(await _mediator.Send(new CreateRoleCommand(request)), "Role created."));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Update(int id, [FromBody] UpdateRoleRequest request)
        => Ok(ApiResponse<RoleDto>.Ok(await _mediator.Send(new UpdateRoleCommand(id, request)), "Updated."));

    [HttpPost("assign")]
    public async Task<ActionResult<ApiResponse<object>>> Assign([FromBody] AssignRoleRequest request)
    {
        await _mediator.Send(new AssignRoleCommand(request.UserId, request.RoleId));
        return Ok(ApiResponse<object>.Ok(null!, "Role assigned."));
    }
}
