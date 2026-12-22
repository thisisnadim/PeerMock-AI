
using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories;

public class AssessmentRepository : IAssessmentRepository
{
    private readonly ApplicationDbContext _context;

    public AssessmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<JobPosting?> GetJobAsync(Guid id, CancellationToken ct)
        => _context.Set<JobPosting>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<InterviewSlot?> GetSlotAsync(Guid id, CancellationToken ct)
        => _context.Set<InterviewSlot>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<InterviewBooking?> GetBookingAsync(Guid id, CancellationToken ct)
        => _context.Set<InterviewBooking>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> HasApplicationAsync(
        Guid jobId, Guid candidateId, CancellationToken ct)
        => _context.Set<JobApplication>().AnyAsync(
            x => x.JobId == jobId && x.CandidateId == candidateId, ct);

    public Task<List<Question>> GetQuestionsAsync(
        Guid jobId, CancellationToken ct)
        => _context.Set<Question>()
            .AsNoTracking()
            .Where(x => x.JobId == jobId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public Task<Question?> GetQuestionAsync(Guid id, CancellationToken ct)
        => _context.Set<Question>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> QuestionUsedAsync(Guid id, CancellationToken ct)
        => _context.Set<Submission>()
            .AnyAsync(x => x.QuestionId == id, ct);

    public void AddQuestion(Question question)
        => _context.Add(question);

    public void RemoveQuestion(Question question)
        => _context.Remove(question);

    public Task<Submission?> GetSubmissionByBookingAsync(
        Guid bookingId, CancellationToken ct)
        => _context.Set<Submission>()
            .FirstOrDefaultAsync(x => x.BookingId == bookingId, ct);

    public Task<Submission?> GetSubmissionAsync(Guid id, CancellationToken ct)
        => _context.Set<Submission>()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public void AddSubmission(Submission submission)
        => _context.Add(submission);

    public Task<Evaluation?> GetEvaluationAsync(
        Guid submissionId, CancellationToken ct)
        => _context.Set<Evaluation>()
            .FirstOrDefaultAsync(x => x.SubmissionId == submissionId, ct);

    public void AddEvaluation(Evaluation evaluation)
        => _context.Add(evaluation);

    public Task<bool> TrySaveAsync(CancellationToken ct)
        => RepositoryWriteHelper.TrySaveAsync(_context, ct);
}
