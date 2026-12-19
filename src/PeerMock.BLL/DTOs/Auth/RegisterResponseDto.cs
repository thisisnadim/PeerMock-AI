using System;
using System.Collections.Generic;
using System.Text;

namespace PeerMock.BLL.DTOs.Auth
{
    public class RegisterResponseDto
    {
        public Guid Id { get; set; }

        public string Role { get; set; } = string.Empty;
    }
}
