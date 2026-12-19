namespace PeerMock.DAL.Models;

public class LedgerEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WalletId { get; set; }
    public Guid EvaluationId { get; set; }
    public int Amount { get; set; }
}
