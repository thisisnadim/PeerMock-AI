namespace PeerMock.BLL.DTOs.Slots
{
    public class InterviewSlotDto
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public DateTimeOffset StartsAtUtc { get; set; }
    }
}