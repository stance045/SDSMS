using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Teachers.Commands;
using SchoolMS.Application.Features.Teachers.DTOs;
using SchoolMS.Application.Features.Teachers.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/teachers")]
[Authorize]
public class TeachersController : ControllerBase
{
    private readonly IMediator _mediator;
    public TeachersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TeacherListDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null)
        => Ok(ApiResponse<PagedResult<TeacherListDto>>.Ok(await _mediator.Send(new GetTeachersQuery(page, size, search))));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TeacherDto>>> GetById(int id)
        => Ok(ApiResponse<TeacherDto>.Ok(await _mediator.Send(new GetTeacherByIdQuery(id))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TeacherDto>>> Create([FromBody] CreateTeacherRequest request)
    {
        var result = await _mediator.Send(new CreateTeacherCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<TeacherDto>.Ok(result, "Teacher created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<TeacherDto>>> Update(int id, [FromBody] UpdateTeacherRequest request)
        => Ok(ApiResponse<TeacherDto>.Ok(await _mediator.Send(new UpdateTeacherCommand(id, request)), "Updated."));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteTeacherCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }

    [HttpPost("assign-subject")]
    public async Task<ActionResult<ApiResponse<object>>> AssignSubject([FromBody] AssignSubjectRequest request)
    {
        await _mediator.Send(new AssignSubjectCommand(request.TeacherId, request.SubjectId, request.ClassId));
        return Ok(ApiResponse<object>.Ok(null!, "Subject assigned."));
    }
}
