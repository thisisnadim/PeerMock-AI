namespace PeerMock.DAL.Models
{
    public class JobPosting
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CompanyId { get; set; }
        public Guid InterviewerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty;
    }
}