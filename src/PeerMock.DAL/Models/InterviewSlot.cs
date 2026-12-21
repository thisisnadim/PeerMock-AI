namespace PeerMock.DAL.Models
{
    public class InterviewSlot
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }
        public DateTimeOffset StartsAtUtc { get; set; }
    }
}