using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class InterviewBookingRepository : IInterviewBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public InterviewBookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InterviewBooking?> GetByIdAsync(
            Guid bookingId,
            CancellationToken ct)
        {
            return await _context.Set<InterviewBooking>()
                .FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        }

        public async Task<bool> HasNonCancelledBookingAsync(
            Guid slotId,
            CancellationToken ct)
        {
            return await _context.Set<InterviewBooking>()
                .AnyAsync(b =>
                    b.SlotId == slotId &&
                    b.Status != "Cancelled", ct);
        }

        public async Task<bool> TryCreateAsync(
            InterviewBooking booking,
            CancellationToken ct)
        {
            await _context.Set<InterviewBooking>()
                .AddAsync(booking, ct);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }

        public async Task<bool> TryUpdateAsync(
            InterviewBooking booking,
            CancellationToken ct)
        {
            _context.Set<InterviewBooking>().Update(booking);

            return await RepositoryWriteHelper
                .TrySaveAsync(_context, ct);
        }
    }
}