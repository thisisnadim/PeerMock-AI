
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces;

public interface IAssessmentRepository
{
    Task<JobPosting?> GetJobAsync(Guid id, CancellationToken ct);
    Task<InterviewSlot?> GetSlotAsync(Guid id, CancellationToken ct);
    Task<InterviewBooking?> GetBookingAsync(Guid id, CancellationToken ct);

    Task<bool> HasApplicationAsync(
        Guid jobId, Guid candidateId, CancellationToken ct);

    Task<List<Question>> GetQuestionsAsync(Guid jobId, CancellationToken ct);
    Task<Question?> GetQuestionAsync(Guid id, CancellationToken ct);
    Task<bool> QuestionUsedAsync(Guid id, CancellationToken ct);

    void AddQuestion(Question question);
    void RemoveQuestion(Question question);

    Task<Submission?> GetSubmissionByBookingAsync(
        Guid bookingId, CancellationToken ct);

    Task<Submission?> GetSubmissionAsync(Guid id, CancellationToken ct);
    void AddSubmission(Submission submission);

    Task<Evaluation?> GetEvaluationAsync(
        Guid submissionId, CancellationToken ct);

    void AddEvaluation(Evaluation evaluation);

    Task<bool> TrySaveAsync(CancellationToken ct);
}
