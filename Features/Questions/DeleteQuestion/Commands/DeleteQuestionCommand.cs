using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Commands
{
    // Internal deletion step.
    // Must be executed through DeleteQuestionOrchestrator
    // after validating question deletion eligibility.
    internal record DeleteQuestionCommand(Guid QuestionId) : IRequest<RequestResponse>;
}
