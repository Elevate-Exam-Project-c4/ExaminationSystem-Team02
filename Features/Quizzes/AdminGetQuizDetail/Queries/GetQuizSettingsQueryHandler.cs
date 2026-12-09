using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries
{
    public sealed class GetQuizSettingsQueryHandler :
        IQueryHandler<GetQuizSettingsQuery, RequestResponse<QuizSettingsResponseDto?>>
    {
        private readonly IGenericRepository<Quiz> _quizRepository;

        public GetQuizSettingsQueryHandler(IGenericRepository<Quiz> quizRepository)
        {
            _quizRepository = quizRepository;
        }


        public async Task<RequestResponse<QuizSettingsResponseDto?>> Handle(GetQuizSettingsQuery query, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetAllAsync()
                .AsNoTracking()
                .Where(q => q.Id == query.QuizId
                    && q.DiplomaId == query.DiplomaId
                    && !q.IsDeleted
                    && !q.Diploma.IsDeleted)
                .Select(q => new QuizSettingsResponseDto(
                    q.Id,
                    q.DiplomaId,
                    q.Title,
                    q.Instructions,
                    q.StartDate,
                    q.EndDate,
                    q.DurationMinutes,
                    q.PassScore,
                    q.MaxAttempts,
                    q.Status.ToString()))
                .FirstOrDefaultAsync(cancellationToken);

            return quiz is null
                ? RequestResponse<QuizSettingsResponseDto?>.Fail(
                    Error.NotFound("Quiz.NotFound", "Quiz not found."))
                : RequestResponse<QuizSettingsResponseDto?>.Ok(quiz);
        }
    }

}
