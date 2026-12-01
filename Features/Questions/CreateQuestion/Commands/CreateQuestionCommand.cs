using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.CreateQuestion.Commands
{
    public record CreateQuestionCommand(string QuestionText, string? Explanation) : IRequest<RequestResponse<Guid>>;
}
