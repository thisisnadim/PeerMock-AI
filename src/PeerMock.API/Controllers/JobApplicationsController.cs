using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeerMock.API.Filters;
using PeerMock.BLL.Interfaces;

namespace PeerMock.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Candidate")]
    [InterviewExceptionFilter]
    [Route("api/v1/jobs/{jobId:guid}/applications")]
    public class JobApplicationsController : InterviewControllerBase
    {
        private readonly IJobApplicationService _service;

        public JobApplicationsController(
            IJobApplicationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Apply(
            Guid jobId,
            CancellationToken ct)
        {
            if (!TryGetActorId(out var candidateId))
            {
                return Unauthorized();
            }

            var application = await _service.ApplyAsync(
                jobId, candidateId, ct);

            return StatusCode(
                StatusCodes.Status201Created,
                application);
        }
    }
}