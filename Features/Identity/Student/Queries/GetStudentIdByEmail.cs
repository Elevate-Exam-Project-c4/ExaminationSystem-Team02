using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Student.Queries;

public sealed record GetStudentIdByEmail(string Email) : IQuery<RequestResponse<Guid>>;

public sealed class GetStudentIdByEmailHandler (UserManager<ApplicationUser> userManager) 
    : IQueryHandler<GetStudentIdByEmail, RequestResponse<Guid>>
{
    public async Task<RequestResponse<Guid>> Handle(GetStudentIdByEmail request, CancellationToken cancellationToken)
    {
        string normalizedEmail = userManager.NormalizeEmail(request.Email.Trim());
        var userId = await userManager.Users
                            .Where(u => u.NormalizedEmail == normalizedEmail)
                            .Select(u => u.Id)
                            .FirstOrDefaultAsync(cancellationToken);
        return userId;
    }
}