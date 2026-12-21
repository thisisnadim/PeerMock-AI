using AutoMapper;
using PeerMock.BLL.DTOs.Ledger;
using PeerMock.BLL.DTOs.Notifications;
using PeerMock.BLL.DTOs.Wallets;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;

namespace PeerMock.BLL.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;
        private readonly IMapper _mapper;

        public WalletService(IWalletRepository walletRepository, IMapper mapper)
        {
            _walletRepository = walletRepository;
            _mapper = mapper;
        }

        public async Task<WalletDto> GetWalletAsync(Guid userId, CancellationToken ct)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct);

            if (wallet is null)
            {
                return new WalletDto { Balance = 0 };
            }

            var balance = await _walletRepository.GetBalanceAsync(wallet.Id, ct);

            return new WalletDto { Balance = balance };
        }

        public async Task<List<LedgerEntryDto>> GetLedgerAsync(Guid userId, CancellationToken ct)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(userId, ct);

            if (wallet is null)
            {
                return new List<LedgerEntryDto>();
            }

            var entries = await _walletRepository.GetLedgerAsync(wallet.Id, ct);

            return _mapper.Map<List<LedgerEntryDto>>(entries);
        }

        public async Task<List<NotificationDto>> GetNotificationsAsync(Guid userId, CancellationToken ct)
        {
            var notifications = await _walletRepository.GetNotificationsAsync(userId, ct);

            return _mapper.Map<List<NotificationDto>>(notifications);
        }
    }
}
