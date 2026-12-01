using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Commands
{
    internal record DeleteQuestionCommand(Guid QuestionId) : IRequest<RequestResponse>;
}
