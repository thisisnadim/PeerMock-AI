using System.ComponentModel.DataAnnotations;

namespace PeerMock.BLL.DTOs.Jobs
{
    public class UpdateJobDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Track { get; set; } = string.Empty;
    }
}