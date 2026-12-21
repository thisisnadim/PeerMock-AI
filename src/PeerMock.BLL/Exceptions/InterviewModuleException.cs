namespace PeerMock.BLL.Exceptions
{
    public enum InterviewError
    {
        Validation,
        Forbidden,
        NotFound,
        Conflict
    }

    public class InterviewModuleException : Exception
    {
        public InterviewError Error { get; }

        public InterviewModuleException(
            InterviewError error,
            string message) : base(message)
        {
            Error = error;
        }
    }
}