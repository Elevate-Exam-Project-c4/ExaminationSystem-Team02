using exam_system.Common.Enums.Account;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.Login.Errors;
using exam_system.Features.Identity.Login.Options;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace exam_system.Features.Identity.Login.Commands;

public sealed record LoginCommand(string Email, string Password)
    : ICommand<RequestResponse<ApplicationUserDto>>;


public sealed class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IOptions<LoginOptions> loginOptions)
: ICommandHandler<LoginCommand, RequestResponse<ApplicationUserDto>>
{
    private readonly LoginOptions _loginSettings = loginOptions.Value;
    public async Task<RequestResponse<ApplicationUserDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if(user is null)
            return LoginErrors.InvalidEmailOrPassword;

        if(await userManager.IsLockedOutAsync(user))
            return LoginErrors.LockedoutAccount;


        var correctPassword = await userManager.CheckPasswordAsync(user, request.Password);
        if (!correctPassword)
        {
            var result = await userManager.AccessFailedAsync(user);
            if (!result.Succeeded)
                return result.Errors.Select(error => new Error(error.Code, error.Description, ErrorType.Failure)).FirstOrDefault()!;
            return LoginErrors.InvalidEmailOrPassword;
        }

        // only active and email-verified account log in
        if(user.Status != AccountStatus.Active || !user.EmailConfirmed)
            return LoginErrors.InactiveAccount;

        if (user.AccessFailedCount > 0)
            user.AccessFailedCount = 0;

        user.LastActivityAt = DateTime.UtcNow;
        return new ApplicationUserDto(
            user.Id,
            user.Email!,
            user.FullName,
            user.UserType);
    }
}