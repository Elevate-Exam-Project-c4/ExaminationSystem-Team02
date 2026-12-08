using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators
{
    public sealed record ConfigureQuizQuestionsOrchestrator(Guid QuizId, IReadOnlyList<ConfigureQuizQuestionItem?>? Questions) : ITransaction<RequestResponse<ConfiguredQuizQuestionsDto>>;
    public sealed record ConfigureQuizQuestionItem(Guid QuestionId,int OrderIndex);
    public sealed class ConfigureQuizQuestionsOrchestratorHandler
        : ITransactionHandler<ConfigureQuizQuestionsOrchestrator,RequestResponse<ConfiguredQuizQuestionsDto>>
    {
        private readonly IMediator _mediator;

        public ConfigureQuizQuestionsOrchestratorHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<ConfiguredQuizQuestionsDto>> Handle(ConfigureQuizQuestionsOrchestrator request,CancellationToken cancellationToken)
        {
            

            var quizResult = await _mediator.Send(
                new GetQuizConfigurationStateQuery(
                    request.QuizId),
                cancellationToken);

            if (!quizResult.Success)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    quizResult.Errors.ToArray());
            }

            var quiz = quizResult.Data!;

            if (quiz.Status != QuizStatus.Draft)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    Error.Conflict(
                        "Quiz.NotDraft",
                        "Only draft quizzes can be configured."));
            }

            if (quiz.HasAttempts)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    Error.Conflict(
                        "Quiz.HasAttempts",
                        "Quiz questions cannot be modified after an attempt has been created."));
            }

            var questions = request.Questions!
                .Select(q => q!)
                .ToList();

            var questionIds = questions
                .Select(q => q.QuestionId)
                .ToList();

            var validationResult = await _mediator.Send(
                new ValidateActiveQuestionsQuery(
                    questionIds),
                cancellationToken);

            if (!validationResult.Success)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    validationResult.Errors.ToArray());
            }

            if (validationResult.Data!.InvalidQuestionIds.Count > 0)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    Error.Validation(
                        "Quiz.InvalidQuestions",
                        "One or more questions do not exist or are deleted.",
                        "Questions"));
            }

            var desiredPositions = questions.ToDictionary(
                q => q.QuestionId,
                q => q.OrderIndex);

            var configurationResult = await _mediator.Send(
                new ConfigureQuizQuestionsCommand(request.QuizId,desiredPositions),cancellationToken);

            if (!configurationResult.Success)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    configurationResult.Errors.ToArray());
            }

            return await _mediator.Send(new GetConfiguredQuizQuestionsQuery(request.QuizId),cancellationToken);
        }
    }
}
