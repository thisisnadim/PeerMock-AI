using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PeerMock.BLL.DTOs.Users
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "Display name is required")]
        [MaxLength(100, ErrorMessage = "Display name cannot exceed 100 characters")]
        public string DisplayName { get; set; } = string.Empty;
    }
}
