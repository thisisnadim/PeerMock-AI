namespace PeerMock.BLL.DTOs.Bookings
{
    public class InterviewBookingDto
    {
        public Guid Id { get; set; }
        public Guid SlotId { get; set; }
        public Guid CandidateId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}