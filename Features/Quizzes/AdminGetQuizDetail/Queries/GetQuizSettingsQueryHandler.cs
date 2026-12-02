using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries
{
    public sealed class GetQuizSettingsQueryHandler : IRequestHandler<GetQuizSettingsQuery, RequestResponse<QuizSettingsResponseDto?>>
    {
        private readonly IGenericRepository<Quiz> _quizRepository;

        public GetQuizSettingsQueryHandler(IGenericRepository<Quiz> quizRepository)
        {
            _quizRepository = quizRepository;
        }


        public async Task<RequestResponse<QuizSettingsResponseDto?>> Handle(GetQuizSettingsQuery query, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetAllAsync()
             .FirstOrDefaultAsync(q => q.Id == query.QuizId && q.DiplomaId == query.DiplomaId, cancellationToken);

            return quiz is null
           ? RequestResponse<QuizSettingsResponseDto?>.Fail(
          Error.NotFound("Quiz.NotFound", "Quiz not found."))
         : RequestResponse<QuizSettingsResponseDto?>.Ok(
         CreateQuizCommandHandler.ToResponse(quiz));
        }
    }

}
