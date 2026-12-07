
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Queries
{
    public sealed record GetQuizForDeletionQuery(
        Guid QuizId
    ) : IQuery<RequestResponse<QuizForDeletionDto>>;


    public sealed class GetQuizForDeletionQueryHandler
        : IQueryHandler<
            GetQuizForDeletionQuery,
            RequestResponse<QuizForDeletionDto>>
    {
        private readonly IGenericRepository<Quiz> _repository;

        public GetQuizForDeletionQueryHandler(
            IGenericRepository<Quiz> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<QuizForDeletionDto?>> Handle(
            GetQuizForDeletionQuery request,
            CancellationToken cancellationToken)
        {
            var quiz = await _repository.GetAll()
                .AsNoTracking()
                .Where(q =>
                    q.Id == request.QuizId &&
                    !q.IsDeleted &&
                    !q.Diploma.IsDeleted)
                .Select(q => new QuizForDeletionDto
                {
                    QuizId = q.Id,
                    DiplomaId = q.DiplomaId,
                    Status = q.Status
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<QuizForDeletionDto?>.Fail(
                    Error.NotFound(
                        "Quiz.NotFound",
                        "Quiz was not found."));
            }

            return RequestResponse<QuizForDeletionDto?>.Ok(quiz);
        }
    }
}
