using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public JobApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(
            Guid jobId,
            Guid candidateId,
            CancellationToken ct)
        {
            return await _context.Set<JobApplication>()
                .AnyAsync(a =>
                    a.JobId == jobId &&
                    a.CandidateId == candidateId, ct);
        }

        public async Task<bool> TryCreateAsync(
            JobApplication application,
            CancellationToken ct)
        {
            await _context.Set<JobApplication>()
                .AddAsync(application, ct);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }
    }
}