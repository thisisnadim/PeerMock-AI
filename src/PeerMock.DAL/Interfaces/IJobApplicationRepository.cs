using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<bool> ExistsAsync(
            Guid jobId,
            Guid candidateId,
            CancellationToken ct);

        Task<bool> TryCreateAsync(
            JobApplication application,
            CancellationToken ct);
    }
}