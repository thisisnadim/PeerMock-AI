using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IInterviewBookingRepository
    {
        Task<InterviewBooking?> GetByIdAsync(
            Guid bookingId,
            CancellationToken ct);

        Task<bool> HasNonCancelledBookingAsync(
            Guid slotId,
            CancellationToken ct);

        Task<bool> TryCreateAsync(
            InterviewBooking booking,
            CancellationToken ct);

        Task<bool> TryUpdateAsync(
            InterviewBooking booking,
            CancellationToken ct);
    }
}