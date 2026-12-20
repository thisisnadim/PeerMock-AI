namespace PeerMock.BLL.Interfaces;

public interface IRewardWriter
{
    Task StageAsync(Guid candidateId, Guid evaluationId, CancellationToken ct);
}
