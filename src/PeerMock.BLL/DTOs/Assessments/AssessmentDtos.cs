
using System.ComponentModel.DataAnnotations;

namespace PeerMock.BLL.DTOs.Assessments;

public class QuestionInputDto
{
    [Required, StringLength(2000)]
    public string Prompt { get; set; } = string.Empty;
}

public class QuestionDto
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public string Prompt { get; set; } = string.Empty;
}

public class CreateSubmissionDto
{
    public Guid QuestionId { get; set; }

    [Required, StringLength(8000)]
    public string Answer { get; set; } = string.Empty;
}

public class SubmissionDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid QuestionId { get; set; }
    public string Answer { get; set; } = string.Empty;
}

public class CreateEvaluationDto
{
    [Required, Range(0, 100)]
    public int? Score { get; set; }

    [Required, StringLength(2000)]
    public string Feedback { get; set; } = string.Empty;
}

public class EvaluationDto
{
    public Guid Id { get; set; }
    public Guid SubmissionId { get; set; }
    public Guid InterviewerId { get; set; }
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
}
