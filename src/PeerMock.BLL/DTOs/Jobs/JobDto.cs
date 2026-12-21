namespace PeerMock.BLL.DTOs.Jobs
{
    public class JobDto
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid InterviewerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty;
    }
}