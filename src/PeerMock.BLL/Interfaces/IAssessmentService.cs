
using PeerMock.BLL.DTOs.Assessments;

namespace PeerMock.BLL.Interfaces;

public interface IAssessmentService
{
    Task<List<QuestionDto>> ListQuestionsAsync(
        Guid jobId, Guid actorId, bool isInterviewer, CancellationToken ct);

    Task<QuestionDto> GetQuestionAsync(
        Guid jobId, Guid questionId, Guid actorId,
        bool isInterviewer, CancellationToken ct);

    Task<QuestionDto> CreateQuestionAsync(
        Guid jobId, Guid interviewerId,
        QuestionInputDto dto, CancellationToken ct);

    Task<QuestionDto> UpdateQuestionAsync(
        Guid jobId, Guid questionId, Guid interviewerId,
        QuestionInputDto dto, CancellationToken ct);

    Task DeleteQuestionAsync(
        Guid jobId, Guid questionId, Guid interviewerId,
        CancellationToken ct);

    Task<SubmissionDto> SubmitAsync(
        Guid bookingId, Guid candidateId,
        CreateSubmissionDto dto, CancellationToken ct);

    Task<SubmissionDto> GetSubmissionAsync(
        Guid bookingId, Guid actorId,
        bool isInterviewer, CancellationToken ct);

    Task<EvaluationDto> GradeAsync(
        Guid submissionId, Guid interviewerId,
        CreateEvaluationDto dto, CancellationToken ct);

    Task<EvaluationDto> GetEvaluationAsync(
        Guid submissionId, Guid actorId,
        bool isInterviewer, CancellationToken ct);
}
