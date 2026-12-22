using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.BLL.DTOs.Users;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/me")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentUserAsync(
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out Guid id))
            {
                return Unauthorized();
            }

            try
            {
                var result = await _service.GetUserByIdAsync(id, ct);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfileAsync(
            [FromBody] UpdateProfileDto dto,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out Guid id))
            {
                return Unauthorized();
            }

            try
            {
                var result = await _service.UpdateProfileAsync(
                    id, dto, ct);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
