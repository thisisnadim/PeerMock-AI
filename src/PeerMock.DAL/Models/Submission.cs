namespace PeerMock.DAL.Models
{
    public class Submission
    {
        public Guid Id { get; set; } = Guid.NewGuid();       
        public string Answer { get; set; } = string.Empty;

        public Guid BookingId { get; set; }
        public Guid QuestionId { get; set; }
    }
}
