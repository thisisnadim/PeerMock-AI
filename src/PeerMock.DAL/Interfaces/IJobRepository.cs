using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IJobRepository
    {
        Task<(IReadOnlyList<JobPosting> Data, int TotalCount)> GetPagedAsync(
            string? track,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

        Task<JobPosting?> GetByIdAsync(Guid jobId, CancellationToken ct);

        Task<bool> TryCreateAsync(JobPosting job, CancellationToken ct);

        Task<bool> TryUpdateAsync(JobPosting job, CancellationToken ct);

        Task<bool> TryDeleteAsync(JobPosting job, CancellationToken ct);


        Task<Guid?> GetInterviewerCompanyIdAsync(
        Guid interviewerId,
        CancellationToken ct);
    }
}