
using AutoMapper;
using PeerMock.BLL.DTOs.Assessments;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Mappings;

public class AssessmentMapper : Profile
{
    public AssessmentMapper()
    {
        CreateMap<Question, QuestionDto>();
        CreateMap<Submission, SubmissionDto>();
        CreateMap<Evaluation, EvaluationDto>();
    }
}
