namespace PeerMock.BLL.DTOs.Ledger
{
    public class LedgerEntryDto
    {
        public Guid Id { get; set; }
        public Guid EvaluationId { get; set; }
        public int Amount { get; set; }
    }
}
