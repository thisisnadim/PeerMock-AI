
using AutoMapper;
using PeerMock.BLL.DTOs.Assessments;
using PeerMock.BLL.Exceptions;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services;

public class AssessmentService : IAssessmentService
{
    private readonly IAssessmentRepository _repo;
    private readonly IRewardWriter _rewards;
    private readonly IWalletRepository _wallets;
    private readonly IMapper _mapper;

    public AssessmentService(
        IAssessmentRepository repo,
        IRewardWriter rewards,
        IWalletRepository wallets,
        IMapper mapper)
    {
        _repo = repo;
        _rewards = rewards;
        _wallets = wallets;
        _mapper = mapper;
    }

    private async Task<JobPosting> JobAsync(
        Guid id, CancellationToken ct)
        => await _repo.GetJobAsync(id, ct)
            ?? throw Error(InterviewError.NotFound, "Job not found.");

    private static InterviewModuleException Error(
        InterviewError error, string text)
        => new(error, text);

    private static void EnsureOwner(
        JobPosting job, Guid interviewer)
    {
        if (job.InterviewerId != interviewer)
            throw Error(
                InterviewError.Forbidden,
                "You do not own this job.");
    }

    private async Task EnsureQuestionAccessAsync(
        JobPosting job, Guid actor,
        bool isInterviewer, CancellationToken ct)
    {
        if (isInterviewer)
            EnsureOwner(job, actor);

        else if (!await _repo.HasApplicationAsync(
            job.Id, actor, ct))
            throw Error(
                InterviewError.Forbidden,
                "Apply for this job first.");
    }

    private async Task<Question> QuestionAsync(
        Guid jobId, Guid questionId, CancellationToken ct)
    {
        var q = await _repo.GetQuestionAsync(questionId, ct);

        if (q is null || q.JobId != jobId)
            throw Error(
                InterviewError.NotFound,
                "Question not found for this job.");

        return q;
    }

    private static string RequiredText(
        string? value, int limit)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            value.Trim().Length > limit)
            throw Error(
                InterviewError.Validation,
                "Invalid text length.");

        return value.Trim();
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        if (!await _repo.TrySaveAsync(ct))
            throw Error(
                InterviewError.Conflict,
                "The write conflicted with existing data.");
    }


    //Questionoperations

    public async Task<List<QuestionDto>> ListQuestionsAsync(
        Guid jobId, Guid actorId,
        bool isInterviewer, CancellationToken ct)
    {
        var job = await JobAsync(jobId, ct);

        await EnsureQuestionAccessAsync(
            job, actorId, isInterviewer, ct);

        return _mapper.Map<List<QuestionDto>>(
            await _repo.GetQuestionsAsync(jobId, ct));
    }

    public async Task<QuestionDto> GetQuestionAsync(
        Guid jobId, Guid questionId, Guid actorId,
        bool isInterviewer, CancellationToken ct)
    {
        var job = await JobAsync(jobId, ct);

        await EnsureQuestionAccessAsync(
            job, actorId, isInterviewer, ct);

        return _mapper.Map<QuestionDto>(
            await QuestionAsync(jobId, questionId, ct));
    }

    public async Task<QuestionDto> CreateQuestionAsync(
        Guid jobId, Guid interviewerId,
        QuestionInputDto dto, CancellationToken ct)
    {
        EnsureOwner(await JobAsync(jobId, ct), interviewerId);

        var q = new Question
        {
            JobId = jobId,
            Prompt = RequiredText(dto.Prompt, 2000)
        };

        _repo.AddQuestion(q);
        await SaveAsync(ct);

        return _mapper.Map<QuestionDto>(q);
    }

    public async Task<QuestionDto> UpdateQuestionAsync(
        Guid jobId, Guid questionId,
        Guid interviewerId, QuestionInputDto dto,
        CancellationToken ct)
    {
        EnsureOwner(await JobAsync(jobId, ct), interviewerId);

        var q = await QuestionAsync(jobId, questionId, ct);

        if (await _repo.QuestionUsedAsync(q.Id, ct))
            throw Error(
                InterviewError.Conflict,
                "An answered question cannot be edited.");

        q.Prompt = RequiredText(dto.Prompt, 2000);

        await SaveAsync(ct);

        return _mapper.Map<QuestionDto>(q);
    }

    public async Task DeleteQuestionAsync(
        Guid jobId, Guid questionId,
        Guid interviewerId, CancellationToken ct)
    {
        EnsureOwner(await JobAsync(jobId, ct), interviewerId);

        var q = await QuestionAsync(jobId, questionId, ct);

        if (await _repo.QuestionUsedAsync(q.Id, ct))
            throw Error(
                InterviewError.Conflict,
                "An answered question cannot be deleted.");

        _repo.RemoveQuestion(q);

        await SaveAsync(ct);
    }

    //Booking access এবং candidate submission


    private async Task<(InterviewBooking Booking, JobPosting Job)>
        BookingAsync(Guid bookingId, CancellationToken ct)
    {
        var booking = await _repo.GetBookingAsync(bookingId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Booking not found.");

        var slot = await _repo.GetSlotAsync(booking.SlotId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Slot not found.");

        return (booking, await JobAsync(slot.JobId, ct));
    }

    private static void EnsureBookingAccess(
        InterviewBooking booking, JobPosting job,
        Guid actor, bool isInterviewer)
    {
        if (isInterviewer)
            EnsureOwner(job, actor);

        else if (booking.CandidateId != actor)
            throw Error(
                InterviewError.Forbidden,
                "You do not own this booking.");
    }

    public async Task<SubmissionDto> SubmitAsync(
        Guid bookingId, Guid candidateId,
        CreateSubmissionDto dto, CancellationToken ct)
    {
        var (booking, job) = await BookingAsync(bookingId, ct);

        EnsureBookingAccess(booking, job, candidateId, false);

        if (booking.Status != "Booked" ||
            await _repo.GetSubmissionByBookingAsync(
                bookingId, ct) != null)
            throw Error(
                InterviewError.Conflict,
                "Booking is not available for submission.");

        if (dto.QuestionId == Guid.Empty)
            throw Error(
                InterviewError.Validation,
                "Question ID is required.");

        var question = await QuestionAsync(
            job.Id, dto.QuestionId, ct);

        var s = new Submission
        {
            BookingId = bookingId,
            QuestionId = question.Id,
            Answer = RequiredText(dto.Answer, 8000)
        };

        _repo.AddSubmission(s);

        booking.Status = "Submitted";

        await SaveAsync(ct);

        return _mapper.Map<SubmissionDto>(s);
    }

    public async Task<SubmissionDto> GetSubmissionAsync(
        Guid bookingId, Guid actorId,
        bool isInterviewer, CancellationToken ct)
    {
        var (booking, job) = await BookingAsync(bookingId, ct);

        EnsureBookingAccess(
            booking, job, actorId, isInterviewer);

        var s = await _repo.GetSubmissionByBookingAsync(
            bookingId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Submission not found.");

        return _mapper.Map<SubmissionDto>(s);
    }

    //Evaluation এবং grading

    public async Task<EvaluationDto> GradeAsync(
        Guid submissionId, Guid interviewerId,
        CreateEvaluationDto dto, CancellationToken ct)
    {
        var s = await _repo.GetSubmissionAsync(
            submissionId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Submission not found.");

        var (booking, job) = await BookingAsync(
            s.BookingId, ct);

        EnsureOwner(job, interviewerId);

        if (booking.Status != "Submitted" ||
            await _repo.GetEvaluationAsync(
                submissionId, ct) != null)
            throw Error(
                InterviewError.Conflict,
                "Submission is not available for grading.");

        if (dto.Score is null ||
            dto.Score < 0 || dto.Score > 100)
            throw Error(
                InterviewError.Validation,
                "Score must be between 0 and 100.");

        if (await _wallets.GetByUserIdAsync(
            booking.CandidateId, ct) is null)
            throw Error(
                InterviewError.Conflict,
                "Candidate wallet is missing.");

        var e = new Evaluation
        {
            SubmissionId = submissionId,
            InterviewerId = interviewerId,
            Score = dto.Score.Value,
            Feedback = RequiredText(dto.Feedback, 2000)
        };

        _repo.AddEvaluation(e);

        await _rewards.StageAsync(
            booking.CandidateId, e.Id, ct);

        booking.Status = "Completed";

        await SaveAsync(ct);

        return _mapper.Map<EvaluationDto>(e);
    }

    public async Task<EvaluationDto> GetEvaluationAsync(
        Guid submissionId, Guid actorId,
        bool isInterviewer, CancellationToken ct)
    {
        var s = await _repo.GetSubmissionAsync(
            submissionId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Submission not found.");

        var (booking, job) = await BookingAsync(
            s.BookingId, ct);

        EnsureBookingAccess(
            booking, job, actorId, isInterviewer);

        var e = await _repo.GetEvaluationAsync(
            submissionId, ct)
            ?? throw Error(
                InterviewError.NotFound,
                "Evaluation not found.");

        return _mapper.Map<EvaluationDto>(e);
    }
}


