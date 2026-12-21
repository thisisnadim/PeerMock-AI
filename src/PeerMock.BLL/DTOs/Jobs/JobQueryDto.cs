using System.ComponentModel.DataAnnotations;

namespace PeerMock.BLL.DTOs.Jobs
{
    public class JobQueryDto
    {
        [StringLength(80)]
        public string? Track { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;
    }
}