using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IInterviewSlotRepository
    {
        Task<InterviewSlot?> GetByIdAsync(
            Guid slotId,
            CancellationToken ct);

        Task<IReadOnlyList<InterviewSlot>> GetByJobIdAsync(
            Guid jobId,
            CancellationToken ct);

        Task<bool> TryCreateAsync(
            InterviewSlot slot,
            CancellationToken ct);
    }
}