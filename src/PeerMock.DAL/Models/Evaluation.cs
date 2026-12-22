namespace PeerMock.DAL.Models
{
    public class Evaluation
    {
        public Guid Id { get; set; } = Guid.NewGuid();
       
        public int Score { get; set; }
        public string Feedback { get; set; } = string.Empty;

        public Guid SubmissionId { get; set; }
        public Guid InterviewerId { get; set; }

    }
}
