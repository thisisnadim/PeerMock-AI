using PeerMock.BLL.DTOs.Bookings;

namespace PeerMock.BLL.Interfaces
{
    public interface IInterviewBookingService
    {
        Task<InterviewBookingDto> CreateAsync(
            Guid candidateId,
            CreateBookingDto dto,
            CancellationToken ct);

        Task<InterviewBookingDto> GetByIdAsync(
            Guid bookingId,
            Guid candidateId,
            CancellationToken ct);

        Task CancelAsync(
            Guid bookingId,
            Guid candidateId,
            CancellationToken ct);
    }
}