using System;
using System.Collections.Generic;
using System.Text;

namespace PeerMock.BLL.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public DateTimeOffset ExpiresAtUtc { get; set; }
    }
}
