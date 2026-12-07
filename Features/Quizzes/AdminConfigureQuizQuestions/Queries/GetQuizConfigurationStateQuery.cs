using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries
{

    public sealed record GetQuizConfigurationStateQuery(Guid QuizId) : IRequest<RequestResponse<QuizConfigurationStateDto>>;

    public sealed class GetQuizConfigurationStateQueryHandler : IRequestHandler<GetQuizConfigurationStateQuery, RequestResponse<QuizConfigurationStateDto>>
    {
        private readonly IGenericRepository<Quiz> _repository;

        public GetQuizConfigurationStateQueryHandler(
            IGenericRepository<Quiz> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<QuizConfigurationStateDto>> Handle(GetQuizConfigurationStateQuery request, CancellationToken cancellationToken)
        {
            // Historical attempts must be considered,
            // including soft-deleted attempts.
            // The active quiz filter is explicitly reapplied.

            var quiz = await _repository.GetAllAsync()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(q => q.Id == request.QuizId &&
                            !q.IsDeleted)
                .Select(q => new QuizConfigurationStateDto(
                    q.Id,
                    q.Status,
                    q.QuizAttempts.Any()
                ))
                .SingleOrDefaultAsync(cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<QuizConfigurationStateDto>.Fail(
                    Error.NotFound("Quiz.NotFound","Quiz was not found."));
            }

            return RequestResponse<QuizConfigurationStateDto>.Ok(quiz);
        }
    }
}
