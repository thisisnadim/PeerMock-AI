using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IWalletRepository
    {
        Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct);

        Task<int> GetBalanceAsync(Guid walletId, CancellationToken ct);

        Task<List<LedgerEntry>> GetLedgerAsync(Guid walletId, CancellationToken ct);

        Task<List<Notification>> GetNotificationsAsync(Guid userId, CancellationToken ct);

        Task AddRewardAsync(LedgerEntry entry, Notification notification, CancellationToken ct);
    }
}
