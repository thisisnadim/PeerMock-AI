using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class RewardWriter : IRewardWriter
    {
        private readonly IWalletRepository _walletRepository;

        public RewardWriter(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task StageAsync(Guid candidateId, Guid evaluationId, CancellationToken ct)
        {
            var wallet = await _walletRepository.GetByUserIdAsync(candidateId, ct);

            if (wallet is null)
            {
                throw new InvalidOperationException("Candidate wallet was not found.");
            }

            var entry = new LedgerEntry
            {
                WalletId = wallet.Id,
                EvaluationId = evaluationId,
                Amount = 1
            };

            var notification = new Notification
            {
                UserId = candidateId,
                EvaluationId = evaluationId,
                Message = "Your answer has been evaluated. You earned 1 practice point."
            };

            await _walletRepository.AddRewardAsync(entry, notification, ct);
        }
    }
}
