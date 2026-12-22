namespace PeerMock.DAL.Models
{
    public class Question
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        public string Prompt { get; set; } = string.Empty;

        public Guid JobId { get; set; }
    }
}
