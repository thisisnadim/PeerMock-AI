using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly ApplicationDbContext _context;

        public WalletRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Set<Wallet>()
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.UserId == userId, ct);
        }

        public async Task<int> GetBalanceAsync(Guid walletId, CancellationToken ct)
        {
            return await _context.Set<LedgerEntry>()
                .Where(e => e.WalletId == walletId)
                .SumAsync(e => e.Amount, ct);
        }

        public async Task<List<LedgerEntry>> GetLedgerAsync(Guid walletId, CancellationToken ct)
        {
            return await _context.Set<LedgerEntry>()
                .AsNoTracking()
                .Where(e => e.WalletId == walletId)
                .OrderBy(e => e.Id)
                .ToListAsync(ct);
        }

        public async Task<List<Notification>> GetNotificationsAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Set<Notification>()
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderBy(n => n.Id)
                .ToListAsync(ct);
        }

        public async Task AddRewardAsync(LedgerEntry entry, Notification notification, CancellationToken ct)
        {
            await _context.Set<LedgerEntry>().AddAsync(entry, ct);
            await _context.Set<Notification>().AddAsync(notification, ct);
        }
    }
}
