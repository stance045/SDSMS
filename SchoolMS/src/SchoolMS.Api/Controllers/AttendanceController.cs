using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Attendance.Commands;
using SchoolMS.Application.Features.Attendance.DTOs;
using SchoolMS.Application.Features.Attendance.Queries;
using SchoolMS.Domain.Enums;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;
    public AttendanceController(IMediator mediator) => _mediator = mediator;

    [HttpGet("class")]
    public async Task<ActionResult<ApiResponse<List<AttendanceDto>>>> GetClassAttendance(
        [FromQuery] int classId, [FromQuery] int sectionId, [FromQuery] DateOnly date)
        => Ok(ApiResponse<List<AttendanceDto>>.Ok(await _mediator.Send(new GetClassAttendanceQuery(classId, sectionId, date))));

    [HttpPost("bulk-mark")]
    public async Task<ActionResult<ApiResponse<object>>> BulkMark([FromBody] BulkAttendanceRequest request)
    {
        await _mediator.Send(new BulkMarkAttendanceCommand(request));
        return Ok(ApiResponse<object>.Ok(null!, "Attendance marked."));
    }

    [HttpPost("teacher")]
    public async Task<ActionResult<ApiResponse<object>>> MarkTeacher(
        [FromBody] TeacherAttendanceDto request)
    {
        await _mediator.Send(new MarkTeacherAttendanceCommand(request.TeacherId, request.Date, Enum.Parse<AttendanceStatus>(request.Status), request.Remarks));
        return Ok(ApiResponse<object>.Ok(null!, "Teacher attendance marked."));
    }

    [HttpGet("report")]
    public async Task<ActionResult<ApiResponse<List<AttendanceReportDto>>>> GetReport(
        [FromQuery] int classId, [FromQuery] DateOnly from, [FromQuery] DateOnly to)
        => Ok(ApiResponse<List<AttendanceReportDto>>.Ok(await _mediator.Send(new GetAttendanceReportQuery(classId, from, to))));
}
