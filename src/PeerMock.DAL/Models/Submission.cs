namespace PeerMock.DAL.Models
{
    public class Submission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BookingId { get; set; }
        public Guid QuestionId { get; set; }
        public string Answer { get; set; } = string.Empty;
    }
}
