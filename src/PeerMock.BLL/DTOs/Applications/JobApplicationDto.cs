namespace PeerMock.BLL.DTOs.Applications
{
    public class JobApplicationDto
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid CandidateId { get; set; }
        public DateTimeOffset AppliedAt { get; set; }
    }
}