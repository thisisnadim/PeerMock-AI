using PeerMock.BLL.DTOs.Slots;

namespace PeerMock.BLL.Interfaces
{
    public interface IInterviewSlotService
    {
        Task<IReadOnlyList<InterviewSlotDto>> GetByJobIdAsync(
            Guid jobId,
            CancellationToken ct);

        Task<InterviewSlotDto> CreateAsync(
            Guid jobId,
            Guid interviewerId,
            CreateSlotDto dto,
            CancellationToken ct);
    }
}