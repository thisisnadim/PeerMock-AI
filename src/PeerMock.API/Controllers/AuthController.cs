using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.BLL.DTOs.Auth;
using PeerMock.BLL.Interfaces;
using PeerMock.BLL.Services;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(
            [FromBody] RegisterDto dto,
            CancellationToken ct)
        {
            try
            {
                var result = await _service.RegisterAsync(dto, ct);

                return StatusCode(201, result);
            }
            catch (DuplicateEmailException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(
            [FromBody] LoginDto dto,
            CancellationToken ct)
        {
            try
            {
                var result = await _service.LoginAsync(dto, ct);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password"
                });
            }
        }
    }
}
