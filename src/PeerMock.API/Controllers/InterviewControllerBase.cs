using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PeerMock.API.Controllers
{
    public abstract class InterviewControllerBase : ControllerBase
    {
        protected bool TryGetActorId(out Guid actorId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            return Guid.TryParse(userId, out actorId)
                && actorId != Guid.Empty;
        }
    }
}