using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class InterviewSlotRepository : IInterviewSlotRepository
    {
        private readonly ApplicationDbContext _context;

        public InterviewSlotRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InterviewSlot?> GetByIdAsync(
            Guid slotId,
            CancellationToken ct)
        {
            return await _context.Set<InterviewSlot>()
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == slotId, ct);
        }

        public async Task<IReadOnlyList<InterviewSlot>> GetByJobIdAsync(
            Guid jobId,
            CancellationToken ct)
        {
            return await _context.Set<InterviewSlot>()
                .AsNoTracking()
                .Where(s => s.JobId == jobId)
                .OrderBy(s => s.StartsAtUtc)
                .ToListAsync(ct);
        }

        public async Task<bool> TryCreateAsync(
            InterviewSlot slot,
            CancellationToken ct)
        {
            await _context.Set<InterviewSlot>()
                .AddAsync(slot, ct);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }
    }
}