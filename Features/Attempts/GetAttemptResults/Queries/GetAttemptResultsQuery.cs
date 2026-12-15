using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.GetAttemptResults.Queries
{
    public record GetAttemptResultsQuery(Guid StudentId,Guid QuizAttemptId) : IRequest<RequestResponse<AttemptResultDto>>;


    public class GetAttemptResultsQueryHandler : IRequestHandler<GetAttemptResultsQuery,RequestResponse<AttemptResultDto>>
    {
        public IGenericRepository<QuizAttempt> _quizAttemptsRepo;

        public GetAttemptResultsQueryHandler(IGenericRepository<QuizAttempt> quizAttemptsRepo)
        {
            _quizAttemptsRepo = quizAttemptsRepo;
        }

        public async Task<RequestResponse<AttemptResultDto>> Handle(GetAttemptResultsQuery query, CancellationToken cancellationToken)
        {
            var attempt = await _quizAttemptsRepo.GetByIdAsync(query.QuizAttemptId, cancellationToken);
            if(attempt != null)
            {
                return RequestResponse<AttemptResultDto>.Fail(Error
                    .NotFound(
                    "AttemptResult.Attempt.NotFound",
                    "Failed to get the Attempt, Attempt Id is wrong"));
            }
            if(attempt.StudentId!=query.StudentId)
            {
                return RequestResponse<AttemptResultDto>.Fail(
                    Error.Forbidden(
                    "Attempt.Forbidden",
                    "You are not allowed to access this attempt."));
            }
                

            if (attempt.Status == AttemptStatus.InProgress)
            {
                return RequestResponse<AttemptResultDto>.Fail(Error
                    .Conflict(
                    "Retreiving.Faluire", 
                    "Can't show the results, attempt is still in progress..."));
            }
            else if (attempt.Status == AttemptStatus.Submitted || attempt.Status == AttemptStatus.TimedOut)
            {
                var LastTime = attempt.Quiz.EndDate.AddMinutes(attempt.Quiz.DurationMinutes);
                var result = new AttemptResultDto
                {
                    AttemptId = attempt.Id,
                    QuizId = attempt.QuizId,
                    QuizTitle = attempt.QuizTitleSnapshot,
                    Passed = attempt.Passed,
                    Score = attempt.Score,
                    SubmissionTime = attempt.SubmittedAt ?? attempt.Deadline,
                    BestScore = _quizAttemptsRepo.GetAll().Where(qa => qa.QuizId == attempt.QuizId&&
                                                                       qa.StudentId==query.StudentId)
                                                          .Max(a => a.Score),
                    DetailedReview = LastTime <= DateTimeOffset.UtcNow
                    ? []
                    : attempt.AttemptQuestions
                    .OrderBy(aq => aq.OrderIndex)
                    .Select(aq => new DetailedَQuestionReviewDto
                    {
                        Question = aq.Text,
                        Choices = aq.AttemptQuestionOptions
                        .OrderBy(ex => ex.OrderIndex)
                        .Select(ex => new ChoiceDto
                        {
                            Text = ex.Text,
                            IsCorrect = ex.IsCorrect
                        }).ToList(),
                        YourChoice = aq.AttemptAnswer?.SelectedOption?.Text ?? "No answer",
                        IsCorrect = aq.AttemptAnswer?.SelectedOption?.IsCorrect ?? false,
                        CorrectChoice = aq.AttemptQuestionOptions.FirstOrDefault(c => c.IsCorrect == true)?.Text,
                        Explanation = aq.Explanation,
                    }).ToList()
                };

                return RequestResponse<AttemptResultDto>.Ok(result);
            }
            else
                return RequestResponse<AttemptResultDto>.Fail(Error
                    .NotFound(
                    "AttemptResult.Attempt.NotFound",
                    "Failed to get the Attempt, Attempt Id is wrong"));
        }
    }
}
