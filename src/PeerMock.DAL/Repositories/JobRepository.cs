using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly ApplicationDbContext _context;

        public JobRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(IReadOnlyList<JobPosting> Data, int TotalCount)> GetPagedAsync(
            string? track,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var query = _context.Set<JobPosting>()
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(track))
            {
                var normalizedTrack = track.Trim().ToLowerInvariant();

                query = query.Where(j =>
                    j.Track.ToLower() == normalizedTrack);
            }

            var totalCount = await query.CountAsync(ct);

            var offset = ((long)pageNumber - 1) * pageSize;

            if (offset >= totalCount)
            {
                return (Array.Empty<JobPosting>(), totalCount);
            }

            var jobs = await query
                .OrderBy(j => j.Id)
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync(ct);

            return (jobs, totalCount);
        }

        public async Task<JobPosting?> GetByIdAsync(
            Guid jobId,
            CancellationToken ct)
        {
            return await _context.Set<JobPosting>()
                .FirstOrDefaultAsync(j => j.Id == jobId, ct);
        }

        public async Task<bool> TryCreateAsync(
            JobPosting job,
            CancellationToken ct)
        {
            await _context.Set<JobPosting>().AddAsync(job, ct);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }

        public async Task<bool> TryUpdateAsync(
            JobPosting job,
            CancellationToken ct)
        {
            _context.Set<JobPosting>().Update(job);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }

        public async Task<bool> TryDeleteAsync(
            JobPosting job,
            CancellationToken ct)
        {
            _context.Set<JobPosting>().Remove(job);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }

        public async Task<Guid?> GetInterviewerCompanyIdAsync(
              Guid interviewerId,
              CancellationToken ct)
             {
              return await _context.Set<User>()
                 .AsNoTracking()
                 .Where(u =>
                  u.Id == interviewerId &&
                  u.Role == "Interviewer")
                 .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);
             }
    }
}