namespace PeerMock.DAL.Models
{
    public class Question
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }
        public string Prompt { get; set; } = string.Empty;
    }
}
