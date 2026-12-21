namespace PeerMock.BLL.Common
{
    public class PagedResultDto<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public IReadOnlyList<T> Data { get; set; } = Array.Empty<T>();
    }
}