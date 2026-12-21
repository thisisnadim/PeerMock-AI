using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.API.Filters;
using PeerMock.BLL.DTOs.Jobs;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize]
    [InterviewExceptionFilter]
    [Route("api/v1/jobs")]
    public class JobsController : InterviewControllerBase
    {
        private readonly IJobService _service;

        public JobsController(IJobService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] JobQueryDto query,
            CancellationToken ct)
        {
            var result = await _service.GetPagedAsync(query, ct);

            return Ok(result);
        }

        [HttpGet("{jobId:guid}")]
        public async Task<IActionResult> GetById(
            Guid jobId,
            CancellationToken ct)
        {
            var job = await _service.GetByIdAsync(jobId, ct);

            return Ok(job);
        }

        [HttpPost]
        [Authorize(Roles = "Interviewer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateJobDto dto,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var interviewerId))
            {
                return Unauthorized();
            }

            var job = await _service.CreateAsync(
                interviewerId, dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { jobId = job.Id },
                job);
        }

        [HttpPut("{jobId:guid}")]
        [Authorize(Roles = "Interviewer")]
        public async Task<IActionResult> Update(
            Guid jobId,
            [FromBody] UpdateJobDto dto,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var interviewerId))
            {
                return Unauthorized();
            }

            var job = await _service.UpdateAsync(
                jobId, interviewerId, dto, ct);

            return Ok(job);
        }

        [HttpDelete("{jobId:guid}")]
        [Authorize(Roles = "Interviewer")]
        public async Task<IActionResult> Delete(
            Guid jobId,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var interviewerId))
            {
                return Unauthorized();
            }

            await _service.DeleteAsync(
                jobId, interviewerId, ct);

            return NoContent();
        }
    }
}