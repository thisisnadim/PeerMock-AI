using PeerMock.BLL.Common;
using PeerMock.BLL.DTOs.Jobs;

namespace PeerMock.BLL.Interfaces
{
    public interface IJobService
    {
        Task<PagedResultDto<JobDto>> GetPagedAsync(
            JobQueryDto query,
            CancellationToken ct);

        Task<JobDto> GetByIdAsync(
            Guid jobId,
            CancellationToken ct);

        Task<JobDto> CreateAsync(
            Guid interviewerId,
            CreateJobDto dto,
            CancellationToken ct);

        Task<JobDto> UpdateAsync(
            Guid jobId,
            Guid interviewerId,
            UpdateJobDto dto,
            CancellationToken ct);

        Task DeleteAsync(
            Guid jobId,
            Guid interviewerId,
            CancellationToken ct);
    }
}