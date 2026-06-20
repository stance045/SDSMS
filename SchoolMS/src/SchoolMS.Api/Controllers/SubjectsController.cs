using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Subjects.Commands;
using SchoolMS.Application.Features.Subjects.DTOs;
using SchoolMS.Application.Features.Subjects.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/subjects")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    public SubjectsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SubjectDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null)
        => Ok(ApiResponse<PagedResult<SubjectDto>>.Ok(await _mediator.Send(new GetSubjectsQuery(page, size, search))));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> GetById(int id)
        => Ok(ApiResponse<SubjectDto>.Ok(await _mediator.Send(new GetSubjectByIdQuery(id))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> Create([FromBody] CreateSubjectRequest request)
    {
        var result = await _mediator.Send(new CreateSubjectCommand(request.Name, request.Code, request.Description, request.IsOptional));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<SubjectDto>.Ok(result, "Subject created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> Update(int id, [FromBody] UpdateSubjectRequest request)
        => Ok(ApiResponse<SubjectDto>.Ok(await _mediator.Send(new UpdateSubjectCommand(id, request.Name, request.Code, request.Description, request.IsOptional))));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteSubjectCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }
}
