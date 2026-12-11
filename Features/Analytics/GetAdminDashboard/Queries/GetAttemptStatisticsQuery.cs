
using exam_system.Common.Enums.Attempt;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Queries
{
    public sealed record GetAttemptStatisticsQuery
        : IQuery<RequestResponse<AttemptStatisticsDto>>;

    public sealed class GetAttemptStatisticsQueryHandler
        : IQueryHandler<GetAttemptStatisticsQuery, RequestResponse<AttemptStatisticsDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;

        public GetAttemptStatisticsQueryHandler(
            IGenericRepository<QuizAttempt> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<AttemptStatisticsDto>> Handle(
            GetAttemptStatisticsQuery request,
            CancellationToken cancellationToken)
        {
            var attempts = _repository.GetAll();

            var statistics = await attempts
                .GroupBy(x => 1)
                .Select(group => new
                {
                    TotalAttempts = group.Count(),

                    CompletedAttempts = group.Count(
                        x => x.Status != AttemptStatus.InProgress),

                    PassedAttempts = group.Count(
                        x => x.Status != AttemptStatus.InProgress
                             && x.Passed == true)
                })
               .SingleOrDefaultAsync(cancellationToken);

            var totalAttempts = statistics?.TotalAttempts ?? 0;
            var completedAttempts = statistics?.CompletedAttempts ?? 0;
            var passedAttempts = statistics?.PassedAttempts ?? 0;

            var overallPassRate = completedAttempts == 0
                ? 0m
                : (decimal)passedAttempts / completedAttempts * 100m;

            var result = new AttemptStatisticsDto
            {
                TotalAttempts = totalAttempts,
                OverallPassRate = overallPassRate
            };

            return RequestResponse<AttemptStatisticsDto>.Ok(result);
        }
    }
}
