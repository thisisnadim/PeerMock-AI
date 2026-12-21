using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.API.Filters;
using PeerMock.BLL.DTOs.Bookings;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Candidate")]
    [InterviewExceptionFilter]
    [Route("api/v1/bookings")]
    public class InterviewBookingsController
        : InterviewControllerBase
    {
        private readonly IInterviewBookingService _service;

        public InterviewBookingsController(
            IInterviewBookingService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBookingDto dto,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var candidateId))
            {
                return Unauthorized();
            }

            var booking = await _service.CreateAsync(
                candidateId, dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { bookingId = booking.Id },
                booking);
        }

        [HttpGet("{bookingId:guid}")]
        public async Task<IActionResult> GetById(
            Guid bookingId,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var candidateId))
            {
                return Unauthorized();
            }

            var booking = await _service.GetByIdAsync(
                bookingId, candidateId, ct);

            return Ok(booking);
        }

        [HttpDelete("{bookingId:guid}")]
        public async Task<IActionResult> Cancel(
            Guid bookingId,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var candidateId))
            {
                return Unauthorized();
            }

            await _service.CancelAsync(
                bookingId, candidateId, ct);

            return NoContent();
        }
    }
}