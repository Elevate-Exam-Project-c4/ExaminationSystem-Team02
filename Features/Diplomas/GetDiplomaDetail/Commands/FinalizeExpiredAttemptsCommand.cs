using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.Diplomas.GetDiplomaDetail.Commands
{
    public sealed record FinalizeExpiredAttemptsCommand(Guid DiplomaId, DateTime AsOf)
       : ICommand<RequestResponse<int>>;

    public sealed class FinalizeExpiredAttemptsCommandHandler(
        IGenericRepository<QuizAttempt> attempts)
        : ICommandHandler<FinalizeExpiredAttemptsCommand, RequestResponse<int>>
    {
        public async Task<RequestResponse<int>> Handle(
            FinalizeExpiredAttemptsCommand request,
            CancellationToken cancellationToken)
        {
            var now = request.AsOf;

            // Score from the immutable snapshots: the selected option's snapshot IsCorrect,
            // over ALL snapshot questions (unanswered counts as wrong).
            var expired = await attempts.GetAllAsync()
                .Where(a => a.Status == AttemptStatus.InProgress
                            && a.Deadline <= now
                            && a.Quiz.DiplomaId == request.DiplomaId
                            && a.Quiz.Status == QuizStatus.Published)
                .OrderBy(a => a.Id) // stable lock order => no deadlocks between parallel requests
                .Select(a => new
                {
                    a.Id,
                    a.Deadline,
                    a.PassScoreSnapshot,
                    Total = a.AttemptQuestions.Count(),
                    Correct = a.AttemptAnswers.Count(
                        x => x.SelectedOption != null && x.SelectedOption.IsCorrect)
                }).ToListAsync(cancellationToken);


            var finalized = 0;

            foreach (var row in expired)
            {
                var score = row.Total == 0
                    ? 0m
                    : Math.Round(row.Correct * 100m / row.Total, 2, MidpointRounding.AwayFromZero);

                var passed = score >= row.PassScoreSnapshot;

                var affected = await attempts.GetAllAsync()
                    .Where(a => a.Id == row.Id && a.Status == AttemptStatus.InProgress)
                    .ExecuteUpdateAsync(set => set
                        .SetProperty(a => a.Status, AttemptStatus.TimedOut)
                        .SetProperty(a => a.SubmittedAt, (DateTime?)row.Deadline)
                        .SetProperty(a => a.Score, (decimal?)score)
                        .SetProperty(a => a.Passed, (bool?)passed)
                        .SetProperty(a => a.NavigationVersion, a => a.NavigationVersion + 1)
                        .SetProperty(a => a.UpdatedAt, now),
                        cancellationToken);

                finalized += affected;
            }

            return RequestResponse<int>.Ok(finalized);
        }
    }

}
