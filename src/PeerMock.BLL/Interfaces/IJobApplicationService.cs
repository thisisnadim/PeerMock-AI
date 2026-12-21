using PeerMock.BLL.DTOs.Applications;

namespace PeerMock.BLL.Interfaces
{
    public interface IJobApplicationService
    {
        Task<JobApplicationDto> ApplyAsync(
            Guid jobId,
            Guid candidateId,
            CancellationToken ct);
    }
}