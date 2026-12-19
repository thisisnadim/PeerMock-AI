using System;
using System.Collections.Generic;
using System.Text;

namespace PeerMock.BLL.DTOs.Users
{
    public class ProfileDto
    {
        public Guid Id { get; set; }

        public string DisplayName { get; set; } = string.Empty;
    }
}
