using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.AcademicYears.Commands;
using SchoolMS.Application.Features.AcademicYears.DTOs;
using SchoolMS.Application.Features.AcademicYears.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/academic-years")]
[Authorize]
public class AcademicYearsController : ControllerBase
{
    private readonly IMediator _mediator;
    public AcademicYearsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<AcademicYearDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null)
    {
        var result = await _mediator.Send(new GetAcademicYearsQuery(page, size, search));
        return Ok(ApiResponse<PagedResult<AcademicYearDto>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> GetById(int id)
    {
        var result = await _mediator.Send(new GetAcademicYearByIdQuery(id));
        return Ok(ApiResponse<AcademicYearDto>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> Create([FromBody] CreateAcademicYearRequest request)
    {
        var result = await _mediator.Send(new CreateAcademicYearCommand(request.Name, request.StartDate, request.EndDate, request.IsCurrent));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<AcademicYearDto>.Ok(result, "Academic year created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<AcademicYearDto>>> Update(int id, [FromBody] UpdateAcademicYearRequest request)
    {
        var result = await _mediator.Send(new UpdateAcademicYearCommand(id, request.Name, request.StartDate, request.EndDate, request.IsCurrent));
        return Ok(ApiResponse<AcademicYearDto>.Ok(result, "Updated successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _mediator.Send(new DeleteAcademicYearCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted successfully."));
    }
}
