using AutoMapper;
using PeerMock.BLL.DTOs.Applications;
using PeerMock.BLL.Exceptions;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobRepository _jobs;
        private readonly IJobApplicationRepository _applications;
        private readonly IMapper _mapper;

        public JobApplicationService(
            IJobRepository jobs,
            IJobApplicationRepository applications,
            IMapper mapper)
        {
            _jobs = jobs;
            _applications = applications;
            _mapper = mapper;
        }

        public async Task<JobApplicationDto> ApplyAsync(
            Guid jobId,
            Guid candidateId,
            CancellationToken ct)
        {
            var job = await _jobs.GetByIdAsync(jobId, ct);

            if (job is null)
            {
                throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Job not found.");
            }

            if (await _applications.ExistsAsync(
                jobId, candidateId, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "You have already applied for this job.");
            }

            var application = new JobApplication
            {
                JobId = jobId,
                CandidateId = candidateId,
                AppliedAt = DateTimeOffset.UtcNow
            };

            if (!await _applications.TryCreateAsync(
                application, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Application could not be created.");
            }

            return _mapper.Map<JobApplicationDto>(application);
        }
    }
}