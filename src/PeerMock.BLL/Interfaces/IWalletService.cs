using PeerMock.BLL.DTOs.Ledger;
using PeerMock.BLL.DTOs.Notifications;
using PeerMock.BLL.DTOs.Wallets;

namespace PeerMock.BLL.Interfaces
{
    public interface IWalletService
    {
        Task<WalletDto> GetWalletAsync(Guid userId, CancellationToken ct);

        Task<List<LedgerEntryDto>> GetLedgerAsync(Guid userId, CancellationToken ct);

        Task<List<NotificationDto>> GetNotificationsAsync(Guid userId, CancellationToken ct);
    }
}
