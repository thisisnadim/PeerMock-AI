using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/me")]
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletsController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("wallet")]
        public async Task<IActionResult> GetWalletAsync(CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await _walletService.GetWalletAsync(userId, ct);

            return Ok(result);
        }

        [HttpGet("ledger")]
        public async Task<IActionResult> GetLedgerAsync(CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await _walletService.GetLedgerAsync(userId, ct);

            return Ok(result);
        }

        [HttpGet("notifications")]
        public async Task<IActionResult> GetNotificationsAsync(CancellationToken ct)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await _walletService.GetNotificationsAsync(userId, ct);

            return Ok(result);
        }

        private bool TryGetUserId(out Guid userId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return Guid.TryParse(value, out userId);
        }
    }
}
