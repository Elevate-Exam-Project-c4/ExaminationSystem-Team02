using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Commands
{
    public sealed record ConfigureQuestionOptionsCommand(
        Guid QuestionId,
        List<QuestionOptionDto> Options
    ) : ICommand<RequestResponse>;


    public sealed class ConfigureQuestionOptionsCommandHandler
        : ICommandHandler<ConfigureQuestionOptionsCommand, RequestResponse>
    {
        private readonly IGenericRepository<QuestionOption> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITransactionContext _transactionContext;

        public ConfigureQuestionOptionsCommandHandler(
            IGenericRepository<QuestionOption> repository,
            IUnitOfWork unitOfWork,
            ITransactionContext transactionContext)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _transactionContext = transactionContext;
        }

        public async Task<RequestResponse> Handle(
            ConfigureQuestionOptionsCommand request,
            CancellationToken cancellationToken)
        {
            if (!_transactionContext.HasActiveTransaction)
            {
                throw new InvalidOperationException(
                    "Question option configuration requires an active transaction.");
            }

            var existingOptions = await _repository.GetAll()
                .IgnoreQueryFilters()
                .AsTracking()
                .Where(x => x.QuestionId == request.QuestionId)
                .ToListAsync(cancellationToken);

            // Phase 1: Deactivate existing active relationships.
            foreach (var existingOption in existingOptions)
            {
                if (!existingOption.IsDeleted)
                {
                    _repository.Delete(existingOption);
                }
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            var existingOptionsLookup = existingOptions
                .ToDictionary(x => x.OptionId);

            // Phase 2: Reactivate or create relationships.
            foreach (var requestedOption in request.Options)
            {
                if (existingOptionsLookup.TryGetValue(
                    requestedOption.OptionId,
                    out var existingOption))
                {
                    existingOption.IsDeleted = false;
                    existingOption.DeletedAt = null;
                    existingOption.IsCorrect = requestedOption.IsCorrect;
                    existingOption.OrderIndex = requestedOption.OrderIndex;

                    _repository.Update(existingOption);
                }
                else
                {
                    var questionOption = new QuestionOption
                    {
                        QuestionId = request.QuestionId,
                        OptionId = requestedOption.OptionId,
                        IsCorrect = requestedOption.IsCorrect,
                        OrderIndex = requestedOption.OrderIndex
                    };

                    await _repository.AddAsync(
                        questionOption,
                        cancellationToken);
                }
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return RequestResponse.Ok();
        }
    }
}