using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Classes.Commands;
using SchoolMS.Application.Features.Classes.DTOs;
using SchoolMS.Application.Features.Classes.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/classes")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly IMediator _mediator;
    public ClassesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ClassDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null, [FromQuery] int? academicYearId = null)
        => Ok(ApiResponse<PagedResult<ClassDto>>.Ok(await _mediator.Send(new GetClassesQuery(page, size, search, academicYearId))));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ClassDto>>> GetById(int id)
        => Ok(ApiResponse<ClassDto>.Ok(await _mediator.Send(new GetClassByIdQuery(id))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClassDto>>> Create([FromBody] CreateClassRequest request)
    {
        var result = await _mediator.Send(new CreateClassCommand(request.Name, request.AcademicYearId, request.Capacity));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ClassDto>.Ok(result, "Class created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<ClassDto>>> Update(int id, [FromBody] UpdateClassRequest request)
        => Ok(ApiResponse<ClassDto>.Ok(await _mediator.Send(new UpdateClassCommand(id, request.Name, request.AcademicYearId, request.Capacity)), "Updated."));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteClassCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }
}
