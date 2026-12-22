using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.API.Filters;
using PeerMock.BLL.DTOs.Slots;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize]
    [InterviewExceptionFilter]
    [Route("api/v1/jobs/{jobId:guid}/slots")]
    public class InterviewSlotsController : InterviewControllerBase
    {
        private readonly IInterviewSlotService _service;

        public InterviewSlotsController(
            IInterviewSlotService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetSlots(
            Guid jobId,
            CancellationToken ct)
        {
            var slots = await _service.GetByJobIdAsync(
                jobId, ct);

            return Ok(slots);
        }

        [HttpPost]
        [Authorize(Roles = "Interviewer")]
        public async Task<IActionResult> CreateSlot(
            Guid jobId,
            [FromBody] CreateSlotDto dto,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var interviewerId))
            {
                return Unauthorized();
            }

            var slot = await _service.CreateAsync(
                jobId,
                interviewerId,
                dto,
                ct);

            return StatusCode(
                StatusCodes.Status201Created,
                slot);
        }
    }
}