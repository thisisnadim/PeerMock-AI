namespace PeerMock.DAL.Models
{
    public class InterviewBooking
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SlotId { get; set; }
        public Guid CandidateId { get; set; }
        public string Status { get; set; } = "Booked";
    }
}