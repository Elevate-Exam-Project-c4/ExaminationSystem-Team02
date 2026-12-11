using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Analytics.GetAdminDashboard.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Analytics.GetAdminDashboard.Orchestrators
{
    public sealed record GetAdminDashboardOrchestrator : IQuery<RequestResponse<AdminDashboardDto>>;
    public sealed class GetAdminDashboardOrchestratorHandler : IQueryHandler<GetAdminDashboardOrchestrator, RequestResponse<AdminDashboardDto>>
    {
        private readonly IMediator mediator;
        private readonly ICacheService cacheService;

        public GetAdminDashboardOrchestratorHandler(
            IMediator mediator,
            ICacheService cacheService)
        {
            this.mediator = mediator;
            this.cacheService = cacheService;
        }
        public async Task<RequestResponse<AdminDashboardDto>> Handle(GetAdminDashboardOrchestrator request, CancellationToken cancellationToken)
        {
            var cacheKey =$"analytics:admin-dashboard:v1:{DateTime.UtcNow:yyyy-MM-dd}";

            var cachedDashboard = await cacheService
                .GetAsync<AdminDashboardDto>(
                    cacheKey,
                    cancellationToken);

            if (cachedDashboard is not null)
            {
                return RequestResponse<AdminDashboardDto>
                    .Ok(cachedDashboard);
            }

            var userResult = await mediator.Send(
                    new GetUserStatisticsQuery(),
                    cancellationToken);
            if (!userResult.Success)
                return userResult.Errors.ToArray();

            var quizResult = await mediator.Send(
                new GetQuizStatisticsQuery(),
                cancellationToken
                );
            if (!quizResult.Success)
                return quizResult.Errors.ToArray();

            var diplomaResult = await mediator.Send(
                new GetDiplomaStatisticsQuery(),
                cancellationToken
                );
            if (!diplomaResult.Success)
                return diplomaResult.Errors.ToArray();

            var AttemptResult = await mediator.Send(
                new GetAttemptStatisticsQuery(),
                cancellationToken
                );
            if (!AttemptResult.Success)
                return AttemptResult.Errors.ToArray();

            var result = new AdminDashboardDto
            {
                TotalAttempts = AttemptResult.Data.TotalAttempts,
                TotalDiplomas = diplomaResult.Data,
                TotalQuizzes = quizResult.Data,
                TotalRegisteredUsers = userResult.Data.TotalRegisteredUsers,
                ActiveUsersToday = userResult.Data.ActiveUsersToday,
                OverallPassRate = AttemptResult.Data.OverallPassRate
            };

            await cacheService.SetAsync(
                cacheKey,
                result,
                TimeSpan.FromMinutes(5),
                cancellationToken);
            return RequestResponse<AdminDashboardDto>.Ok(result);


        }
    }
    
    


}
