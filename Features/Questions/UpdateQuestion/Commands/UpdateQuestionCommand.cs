using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestion.Commands
{
    public record UpdateQuestionCommand(Guid Id,string? QuestionText,string? Explanation) : IRequest<RequestResponse>;
}
