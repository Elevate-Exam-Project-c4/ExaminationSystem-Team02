using exam_system.Common.Messaging;
using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators
{
    public sealed record ConfigureQuestionOptionsOrchestrator(
    Guid QuestionId,
    List<QuestionOptionDto> Options)
    : ISerializableTransaction<RequestResponse>;


    public sealed class ConfigureQuestionOptionsOrchestratorHandler
        : ITransactionHandler<
            ConfigureQuestionOptionsOrchestrator,
            RequestResponse>
    {
        private readonly IMediator _mediator;

        public ConfigureQuestionOptionsOrchestratorHandler(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse> Handle(
            ConfigureQuestionOptionsOrchestrator request,
            CancellationToken cancellationToken)
        {
            // Step 1: Validate question modification eligibility.
            var state = await _mediator.Send(
                new GetQuestionModificationStateQuery(
                    request.QuestionId),
                cancellationToken);

            if (!state.Success)
            {
                return RequestResponse.Fail(
                    state.Errors.ToArray());
            }

            if (state.Data.IsLocked)
            {
                return RequestResponse.Fail(
                    Error.Conflict(
                        "Question.Locked",
                        "Question options cannot be configured because " +
                        "the question is used by a published or " +
                        "previously attempted quiz."));
            }

            // Step 2: Retrieve requested active options.
            var optionIds = request.Options
                .Select(x => x.OptionId)
                .ToList();

            var optionsResult = await _mediator.Send(
                new GetOptionsForConfigurationQuery(optionIds),
                cancellationToken);

            if (!optionsResult.Success)
            {
                return RequestResponse.Fail(
                    optionsResult.Errors.ToArray());
            }

            var activeOptions = optionsResult.Data;

            // Step 3: Validate that all requested options exist.
            if (activeOptions.Count != optionIds.Count)
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "QuestionOptions.InvalidOptions",
                        "One or more selected options do not exist " +
                        "or have been deleted."));
            }

            // Step 4: Validate option texts.
            if (activeOptions.Any(
                x => string.IsNullOrWhiteSpace(x.Text)))
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "QuestionOptions.EmptyText",
                        "Selected options must have non-empty text."));
            }

            var distinctTextCount = activeOptions
                .Select(x => x.Text.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            if (distinctTextCount != activeOptions.Count)
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "QuestionOptions.DuplicateText",
                        "Selected options must have distinct text."));
            }

            // Step 5: Save the complete configuration.
            var configureResult = await _mediator.Send(
                new ConfigureQuestionOptionsCommand(
                    request.QuestionId,
                    request.Options),
                cancellationToken);

            return configureResult;
        }
    }
}