using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Dashboard.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    public DashboardController(IMediator mediator) => _mediator = mediator;

    [HttpGet("kpi")]
    public async Task<ActionResult<ApiResponse<DashboardKpiDto>>> GetKpi()
        => Ok(ApiResponse<DashboardKpiDto>.Ok(await _mediator.Send(new GetDashboardKpiQuery())));
}
