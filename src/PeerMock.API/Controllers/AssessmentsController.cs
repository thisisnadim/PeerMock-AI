
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.API.Filters;
using PeerMock.BLL.DTOs.Assessments;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers;

[ApiController]
[Authorize(Roles = "Candidate,Interviewer")]
[InterviewExceptionFilter]
[Route("api/v1")]
public class AssessmentsController : InterviewControllerBase
{
    private readonly IAssessmentService _service;

    public AssessmentsController(IAssessmentService service)
    {
        _service = service;
    }

    [HttpGet("jobs/{jobId:guid}/questions")]
    public async Task<IActionResult> ListQuestions(
        Guid jobId, CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        return Ok(await _service.ListQuestionsAsync(
            jobId, actor, User.IsInRole("Interviewer"), ct));
    }

    [HttpGet("jobs/{jobId:guid}/questions/{questionId:guid}")]
    public async Task<IActionResult> GetQuestion(
        Guid jobId, Guid questionId, CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        return Ok(await _service.GetQuestionAsync(
            jobId, questionId, actor,
            User.IsInRole("Interviewer"), ct));
    }

    [HttpPost("jobs/{jobId:guid}/questions")]
    [Authorize(Roles = "Interviewer")]
    public async Task<IActionResult> CreateQuestion(
        Guid jobId, [FromBody] QuestionInputDto dto,
        CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        var result = await _service.CreateQuestionAsync(
            jobId, actor, dto, ct);

        return CreatedAtAction(
            nameof(GetQuestion),
            new { jobId, questionId = result.Id },
            result);
    }

    [HttpPut("jobs/{jobId:guid}/questions/{questionId:guid}")]
    [Authorize(Roles = "Interviewer")]
    public async Task<IActionResult> UpdateQuestion(
        Guid jobId, Guid questionId,
        [FromBody] QuestionInputDto dto,
        CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        return Ok(await _service.UpdateQuestionAsync(
            jobId, questionId, actor, dto, ct));
    }

    [HttpDelete("jobs/{jobId:guid}/questions/{questionId:guid}")]
    [Authorize(Roles = "Interviewer")]
    public async Task<IActionResult> DeleteQuestion(
        Guid jobId, Guid questionId, CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        await _service.DeleteQuestionAsync(
            jobId, questionId, actor, ct);

        return NoContent();
    }

    [HttpPost("bookings/{bookingId:guid}/submission")]
    [Authorize(Roles = "Candidate")]
    public async Task<IActionResult> Submit(
        Guid bookingId, [FromBody] CreateSubmissionDto dto,
        CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        var result = await _service.SubmitAsync(
            bookingId, actor, dto, ct);

        return CreatedAtAction(
            nameof(GetSubmission),
            new { bookingId }, result);
    }

    [HttpGet("bookings/{bookingId:guid}/submission")]
    public async Task<IActionResult> GetSubmission(
        Guid bookingId, CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        return Ok(await _service.GetSubmissionAsync(
            bookingId, actor,
            User.IsInRole("Interviewer"), ct));
    }

    [HttpPost("submissions/{submissionId:guid}/evaluation")]
    [Authorize(Roles = "Interviewer")]
    public async Task<IActionResult> Grade(
        Guid submissionId,
        [FromBody] CreateEvaluationDto dto,
        CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        var result = await _service.GradeAsync(
            submissionId, actor, dto, ct);

        return CreatedAtAction(
            nameof(GetEvaluation),
            new { submissionId }, result);
    }

    [HttpGet("submissions/{submissionId:guid}/evaluation")]
    public async Task<IActionResult> GetEvaluation(
        Guid submissionId, CancellationToken ct)
    {
        if (!TryGetActorId(out var actor))
            return Unauthorized();

        return Ok(await _service.GetEvaluationAsync(
            submissionId, actor,
            User.IsInRole("Interviewer"), ct));
    }
}
