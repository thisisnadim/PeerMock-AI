using AutoMapper;
using PeerMock.BLL.Common;
using PeerMock.BLL.DTOs.Jobs;
using PeerMock.BLL.Exceptions;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _repository;
        private readonly IMapper _mapper;

        public JobService(
            IJobRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<JobDto>> GetPagedAsync(
            JobQueryDto query,
            CancellationToken ct)
        {
            if (query.PageNumber < 1 ||
                query.PageSize < 1 ||
                query.PageSize > 50)
            {
                throw new InterviewModuleException(
                    InterviewError.Validation,
                    "Invalid pagination parameters.");
            }

            var (data, totalCount) = await _repository.GetPagedAsync(
                query.Track,
                query.PageNumber,
                query.PageSize,
                ct);

            return new PagedResultDto<JobDto>
            {
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                Data = _mapper.Map<List<JobDto>>(data)
            };
        }

        public async Task<JobDto> GetByIdAsync(
            Guid jobId,
            CancellationToken ct)
        {
            var job = await FindJobAsync(jobId, ct);

            return _mapper.Map<JobDto>(job);
        }

        public async Task<JobDto> CreateAsync(
            Guid interviewerId,
            CreateJobDto dto,
            CancellationToken ct)
        {
            ValidateJob(dto.Title, dto.Track);

            var companyId = await _repository
                .GetInterviewerCompanyIdAsync(interviewerId, ct);

            if (companyId is null)
            {
                throw new InterviewModuleException(
                    InterviewError.Forbidden,
                    "Interviewer must belong to a company.");
            }

            var job = new JobPosting
            {
                CompanyId = companyId.Value,
                InterviewerId = interviewerId,
                Title = dto.Title.Trim(),
                Track = dto.Track.Trim()
            };

            if (!await _repository.TryCreateAsync(job, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Job could not be created.");
            }

            return _mapper.Map<JobDto>(job);
        }

        public async Task<JobDto> UpdateAsync(
            Guid jobId,
            Guid interviewerId,
            UpdateJobDto dto,
            CancellationToken ct)
        {
            ValidateJob(dto.Title, dto.Track);

            var job = await FindJobAsync(jobId, ct);

            EnsureOwner(job, interviewerId);

            job.Title = dto.Title.Trim();
            job.Track = dto.Track.Trim();

            if (!await _repository.TryUpdateAsync(job, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Job could not be updated.");
            }

            return _mapper.Map<JobDto>(job);
        }

        public async Task DeleteAsync(
            Guid jobId,
            Guid interviewerId,
            CancellationToken ct)
        {
            var job = await FindJobAsync(jobId, ct);

            EnsureOwner(job, interviewerId);

            if (!await _repository.TryDeleteAsync(job, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Job has related records and cannot be deleted.");
            }
        }

        private async Task<JobPosting> FindJobAsync(
            Guid jobId,
            CancellationToken ct)
        {
            return await _repository.GetByIdAsync(jobId, ct)
                ?? throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Job not found.");
        }

        private static void EnsureOwner(
            JobPosting job,
            Guid interviewerId)
        {
            if (job.InterviewerId != interviewerId)
            {
                throw new InterviewModuleException(
                    InterviewError.Forbidden,
                    "You do not own this job.");
            }
        }

        private static void ValidateJob(
            string title,
            string track)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(track) ||
                title.Trim().Length > 150 ||
                track.Trim().Length > 80)
            {
                throw new InterviewModuleException(
                    InterviewError.Validation,
                    "Invalid job title or track.");
            }
        }
    }
}