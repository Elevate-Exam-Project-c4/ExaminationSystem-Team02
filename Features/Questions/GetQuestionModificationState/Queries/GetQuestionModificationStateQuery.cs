using exam_system.Features.Questions.GetQuestionModificationState.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.GetQuestionModificationState.Queries
{
    public record GetQuestionModificationStateQuery(Guid QuestionId) : IRequest<RequestResponse<GetQuestionModificationStateDto>>;
}
