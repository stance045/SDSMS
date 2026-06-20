using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Fees.Commands;
using SchoolMS.Application.Features.Fees.DTOs;
using SchoolMS.Application.Features.Fees.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/fees")]
[Authorize]
public class FeesController : ControllerBase
{
    private readonly IMediator _mediator;
    public FeesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("structures")]
    public async Task<ActionResult<ApiResponse<PagedResult<FeeStructureDto>>>> GetStructures([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] int? classId = null, [FromQuery] int? academicYearId = null)
        => Ok(ApiResponse<PagedResult<FeeStructureDto>>.Ok(await _mediator.Send(new GetFeeStructuresQuery(page, size, classId, academicYearId))));

    [HttpPost("structures")]
    public async Task<ActionResult<ApiResponse<FeeStructureDto>>> CreateStructure([FromBody] CreateFeeStructureRequest request)
    {
        var result = await _mediator.Send(new CreateFeeStructureCommand(request));
        return Ok(ApiResponse<FeeStructureDto>.Ok(result, "Fee structure created."));
    }

    [HttpPut("structures/{id:int}")]
    public async Task<ActionResult<ApiResponse<FeeStructureDto>>> UpdateStructure(int id, [FromBody] UpdateFeeStructureRequest request)
        => Ok(ApiResponse<FeeStructureDto>.Ok(await _mediator.Send(new UpdateFeeStructureCommand(id, request))));

    [HttpDelete("structures/{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteStructure(int id)
    {
        await _mediator.Send(new DeleteFeeStructureCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Deleted."));
    }

    [HttpGet("payments")]
    public async Task<ActionResult<ApiResponse<PagedResult<FeePaymentDto>>>> GetPayments([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] int? studentId = null)
        => Ok(ApiResponse<PagedResult<FeePaymentDto>>.Ok(await _mediator.Send(new GetFeePaymentsQuery(page, size, studentId))));

    [HttpPost("collect")]
    public async Task<ActionResult<ApiResponse<FeePaymentDto>>> Collect([FromBody] CollectFeeRequest request)
    {
        var result = await _mediator.Send(new CollectFeeCommand(request));
        return Ok(ApiResponse<FeePaymentDto>.Ok(result, "Fee collected. Receipt generated."));
    }

    [HttpGet("outstanding")]
    public async Task<ActionResult<ApiResponse<List<OutstandingFeeDto>>>> Outstanding([FromQuery] int academicYearId, [FromQuery] int? classId = null)
        => Ok(ApiResponse<List<OutstandingFeeDto>>.Ok(await _mediator.Send(new GetOutstandingFeesQuery(academicYearId, classId))));
}
