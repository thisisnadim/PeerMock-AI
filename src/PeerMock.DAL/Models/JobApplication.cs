namespace PeerMock.DAL.Models
{
    public class JobApplication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }
        public Guid CandidateId { get; set; }
        public DateTimeOffset AppliedAt { get; set; }
    }
}