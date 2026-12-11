using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Analytics.GetAdminDashboard.Dtos;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Queries
{
    public sealed record GetUserStatisticsQuery : IQuery<RequestResponse<UserStatisticsDto>>;
    public sealed class GetUserStatisticsQueryHandler : IQueryHandler<GetUserStatisticsQuery, RequestResponse<UserStatisticsDto>>
    {
        private readonly UserManager<ApplicationUser> userManager;

        public GetUserStatisticsQueryHandler(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }
        public async Task<RequestResponse<UserStatisticsDto>> Handle(GetUserStatisticsQuery request, CancellationToken cancellationToken)
        {
            var Users = userManager.Users.Where(user => !user.IsDeleted);
            var TotalRegisteredUsers = await Users.CountAsync(cancellationToken);
            var todayStartUtc = DateTime.UtcNow.Date;
            var tomorrowStartUtc = todayStartUtc.AddDays(1);
            var activeUsersToday = await Users.CountAsync(
                user => user.LastActivityAt.HasValue &&
                user.LastActivityAt >= todayStartUtc &&
                user.LastActivityAt < tomorrowStartUtc,
                cancellationToken
                );
            var result = new UserStatisticsDto
            {
                TotalRegisteredUsers = TotalRegisteredUsers,
                ActiveUsersToday = activeUsersToday
            };
            return RequestResponse<UserStatisticsDto>.Ok(result);
        }
    }
}
