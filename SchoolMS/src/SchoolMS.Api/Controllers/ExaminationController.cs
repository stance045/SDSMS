using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Application.Common.Models;
using SchoolMS.Application.Features.Examination.Commands;
using SchoolMS.Application.Features.Examination.DTOs;
using SchoolMS.Application.Features.Examination.Queries;

namespace SchoolMS.Api.Controllers;

[ApiController]
[Route("api/v1/exams")]
[Authorize]
public class ExaminationController : ControllerBase
{
    private readonly IMediator _mediator;
    public ExaminationController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ExamDto>>>> Get([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] int? classId = null, [FromQuery] int? academicYearId = null)
        => Ok(ApiResponse<PagedResult<ExamDto>>.Ok(await _mediator.Send(new GetExamsQuery(page, size, classId, academicYearId))));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ExamDto>>> Create([FromBody] CreateExamRequest request)
    {
        var result = await _mediator.Send(new CreateExamCommand(request));
        return Ok(ApiResponse<ExamDto>.Ok(result, "Exam created."));
    }

    [HttpGet("{id:int}/subjects")]
    public async Task<ActionResult<ApiResponse<List<ExamSubjectDto>>>> GetSubjects(int id)
        => Ok(ApiResponse<List<ExamSubjectDto>>.Ok(await _mediator.Send(new GetExamSubjectsQuery(id))));

    [HttpPost("subjects")]
    public async Task<ActionResult<ApiResponse<ExamSubjectDto>>> AddSubject([FromBody] AddExamSubjectRequest request)
        => Ok(ApiResponse<ExamSubjectDto>.Ok(await _mediator.Send(new AddExamSubjectCommand(request)), "Subject added."));

    [HttpPost("marks")]
    public async Task<ActionResult<ApiResponse<object>>> EnterMarks([FromBody] EnterMarksRequest request)
    {
        await _mediator.Send(new EnterMarksCommand(request));
        return Ok(ApiResponse<object>.Ok(null!, "Marks saved."));
    }

    [HttpPost("{id:int}/publish")]
    public async Task<ActionResult<ApiResponse<object>>> Publish(int id)
    {
        await _mediator.Send(new PublishResultCommand(id));
        return Ok(ApiResponse<object>.Ok(null!, "Results published."));
    }

    [HttpGet("{examId:int}/result/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<ResultDto>>> GetResult(int examId, int studentId)
        => Ok(ApiResponse<ResultDto>.Ok(await _mediator.Send(new GetStudentResultQuery(examId, studentId))));
}
