using exam_system.Domain.Entities.Questions;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries
{
    public sealed record ValidateActiveQuestionsQuery(
        IReadOnlyList<Guid> QuestionIds
    ) : IRequest<RequestResponse<ActiveQuestionsValidationDto>>;

    public sealed class ValidateActiveQuestionsQueryHandler : IRequestHandler<ValidateActiveQuestionsQuery, RequestResponse<ActiveQuestionsValidationDto>>
    {
        private readonly IGenericRepository<Question> _repository;

        public ValidateActiveQuestionsQueryHandler(
            IGenericRepository<Question> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<ActiveQuestionsValidationDto>> Handle(ValidateActiveQuestionsQuery request, CancellationToken cancellationToken)
        {
            if (request.QuestionIds.Count == 0)
            {
                return RequestResponse<ActiveQuestionsValidationDto>.Ok(
                    new ActiveQuestionsValidationDto(
                        Array.Empty<Guid>()));
            }

            var existingIds = await _repository.GetAllAsync()
                .AsNoTracking()
                .Where(q => !q.IsDeleted &&
                    request.QuestionIds.Contains(q.Id))
                .Select(q => q.Id)
                .ToListAsync(cancellationToken);

            var invalidIds = request.QuestionIds
                .Except(existingIds)
                .ToList();

            return RequestResponse<ActiveQuestionsValidationDto>.Ok(
                new ActiveQuestionsValidationDto(invalidIds));
        }
}
}
