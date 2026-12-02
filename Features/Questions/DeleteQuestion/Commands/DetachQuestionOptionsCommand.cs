using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Commands
{
    internal record DetachQuestionOptionsCommand(Guid QuestionId) : IRequest<RequestResponse>;
}
