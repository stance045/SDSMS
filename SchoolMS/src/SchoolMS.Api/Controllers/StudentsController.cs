using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Students.Commands;
using SchoolMS.Application.Features.Students.DTOs;
using SchoolMS.Application.Features.Students.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public StudentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<StudentListDto>>>> Get(
        [FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null,
        [FromQuery] int? classId = null, [FromQuery] int? sectionId = null, [FromQuery] int? academicYearId = null)
        => Ok(ApiResponse<PagedResult<StudentListDto>>.Ok(await _mediator.Send(new GetStudentsQuery(page, size, search, classId, sectionId, academicYearId))));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetById(int id)
        => Ok(ApiResponse<StudentDto>.Ok(await _mediator.Send(new GetStudentByIdQuery(id))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Create([FromBody] CreateStudentRequest request)
    {
        var result = await _mediator.Send(new CreateStudentCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<StudentDto>.Ok(result, "Student admitted."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Update(int id, [FromBody] UpdateStudentRequest request)
        => Ok(ApiResponse<StudentDto>.Ok(await _mediator.Send(new UpdateStudentCommand(id, request)), "Updated."));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteStudentCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }

    [HttpPost("promote")]
    public async Task<ActionResult<ApiResponse<object>>> Promote([FromBody] PromoteStudentRequest request)
    {
        await _mediator.Send(new PromoteStudentsCommand(request));
        return Ok(ApiResponse<object>.Ok(null!, "Students promoted successfully."));
    }
}
