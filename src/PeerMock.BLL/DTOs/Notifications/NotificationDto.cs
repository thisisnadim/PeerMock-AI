namespace PeerMock.BLL.DTOs.Notifications
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid EvaluationId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
