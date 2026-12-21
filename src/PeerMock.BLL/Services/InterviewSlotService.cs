using AutoMapper;
using PeerMock.BLL.DTOs.Slots;
using PeerMock.BLL.Exceptions;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class InterviewSlotService : IInterviewSlotService
    {
        private readonly IJobRepository _jobs;
        private readonly IInterviewSlotRepository _slots;
        private readonly IMapper _mapper;

        public InterviewSlotService(
            IJobRepository jobs,
            IInterviewSlotRepository slots,
            IMapper mapper)
        {
            _jobs = jobs;
            _slots = slots;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<InterviewSlotDto>> GetByJobIdAsync(
            Guid jobId,
            CancellationToken ct)
        {
            if (await _jobs.GetByIdAsync(jobId, ct) is null)
            {
                throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Job not found.");
            }

            var slots = await _slots.GetByJobIdAsync(jobId, ct);

            return _mapper.Map<List<InterviewSlotDto>>(slots);
        }

        public async Task<InterviewSlotDto> CreateAsync(
            Guid jobId,
            Guid interviewerId,
            CreateSlotDto dto,
            CancellationToken ct)
        {
            var job = await _jobs.GetByIdAsync(jobId, ct)
                ?? throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Job not found.");

            if (job.InterviewerId != interviewerId)
            {
                throw new InterviewModuleException(
                    InterviewError.Forbidden,
                    "You do not own this job.");
            }

            if (dto.StartsAtUtc <= DateTimeOffset.UtcNow)
            {
                throw new InterviewModuleException(
                    InterviewError.Validation,
                    "Interview slot must be in the future.");
            }

            var slot = new InterviewSlot
            {
                JobId = jobId,
                StartsAtUtc = dto.StartsAtUtc.ToUniversalTime()
            };

            if (!await _slots.TryCreateAsync(slot, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Interview slot could not be created.");
            }

            return _mapper.Map<InterviewSlotDto>(slot);
        }
    }
}