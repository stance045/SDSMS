using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Sections.Commands;
using SchoolMS.Application.Features.Sections.DTOs;
using SchoolMS.Application.Features.Sections.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/sections")]
[Authorize]
public class SectionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public SectionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SectionDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null, [FromQuery] int? classId = null)
        => Ok(ApiResponse<PagedResult<SectionDto>>.Ok(await _mediator.Send(new GetSectionsQuery(page, size, search, classId))));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SectionDto>>> GetById(int id)
        => Ok(ApiResponse<SectionDto>.Ok(await _mediator.Send(new GetSectionByIdQuery(id))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SectionDto>>> Create([FromBody] CreateSectionRequest request)
    {
        var result = await _mediator.Send(new CreateSectionCommand(request.Name, request.ClassId, request.Capacity));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<SectionDto>.Ok(result, "Section created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<SectionDto>>> Update(int id, [FromBody] UpdateSectionRequest request)
        => Ok(ApiResponse<SectionDto>.Ok(await _mediator.Send(new UpdateSectionCommand(id, request.Name, request.ClassId, request.Capacity)), "Updated."));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteSectionCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }
}
