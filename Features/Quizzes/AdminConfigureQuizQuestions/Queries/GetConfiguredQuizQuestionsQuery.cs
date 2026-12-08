using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Queries
{
    public sealed record GetConfiguredQuizQuestionsQuery(Guid QuizId
    ) : IRequest<RequestResponse<ConfiguredQuizQuestionsDto>>;

    public sealed class GetConfiguredQuizQuestionsQueryHandler:IRequestHandler<GetConfiguredQuizQuestionsQuery, RequestResponse<ConfiguredQuizQuestionsDto>>
    {
        private readonly IGenericRepository<Quiz> _repository;

        public GetConfiguredQuizQuestionsQueryHandler(
            IGenericRepository<Quiz> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<ConfiguredQuizQuestionsDto>> Handle(GetConfiguredQuizQuestionsQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _repository.GetAllAsync()
                 .AsNoTracking()
                 .Where(q => q.Id == request.QuizId &&
                             !q.IsDeleted)
                 .Select(q => new
                 {
                     q.Id,

                     Questions = q.QuizQuestions
                         .Where(qq => !qq.IsDeleted &&
                                      !qq.Question.IsDeleted)
                         .OrderBy(qq => qq.OrderIndex)
                         .Select(qq => new
                         {
                             qq.QuestionId,
                             qq.Question.QuestionText,
                             qq.OrderIndex,

                             Options = qq.Question.QuestionOptions
                                 .Where(qo => !qo.IsDeleted &&
                                              !qo.Option.IsDeleted)
                                 .Select(qo => new
                                 {
                                     qo.OptionId,
                                     qo.Option.Text,
                                     qo.IsCorrect
                                 })
                                 .ToList()
                         })
                         .ToList()
                 })
                 .SingleOrDefaultAsync(cancellationToken);

            if (quiz is null)
            {
                return RequestResponse<ConfiguredQuizQuestionsDto>.Fail(
                    Error.NotFound(
                        "Quiz.NotFound",
                        "Quiz was not found."));
            }

            var questions = quiz.Questions
                .Select(question =>
                {
                    var options = question.Options;

                    var isReady =
                        options.Count >= 2 &&

                        options.All(o =>
                            !string.IsNullOrWhiteSpace(o.Text)) &&

                        options.Select(o => o.OptionId)
                            .Distinct()
                            .Count() == options.Count &&

                        options.Select(o => o.Text.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .Count() == options.Count &&

                        options.Count(o => o.IsCorrect) == 1;

                    return new ConfiguredQuizQuestionDto(
                        question.QuestionId,
                        question.QuestionText,
                        question.OrderIndex,
                        isReady
                    );
                })
                .ToList();

            var result = new ConfiguredQuizQuestionsDto(
                quiz.Id,
                questions
            );

            return RequestResponse<ConfiguredQuizQuestionsDto>.Ok(result);
        }
    }
}
