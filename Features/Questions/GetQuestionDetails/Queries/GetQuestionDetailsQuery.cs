using exam_system.Features.Questions.GetQuestionDetails.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.GetQuestionDetails.Queries
{
    public record GetQuestionDetailsQuery(Guid Id) : IRequest<RequestResponse<GetQuestionDetailsDto>>;
}
