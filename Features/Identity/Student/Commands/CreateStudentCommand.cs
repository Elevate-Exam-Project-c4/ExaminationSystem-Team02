using exam_system.Common.Enums.Account;
using exam_system.Common.Enums.User;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Queries;
using exam_system.Features.Identity.Student.Dto;
using exam_system.Features.Identity.Student.Errors;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Student.Commands;

public sealed record CreateStudentCommand (string FullName, string Email, string Password)
    : ICommand<RequestResponse<StudentDto>>;


public sealed class CreateStudentCommandHandler(
    IMediator mediator,
    UserManager<ApplicationUser> userManager)
    : ICommandHandler<CreateStudentCommand, RequestResponse<StudentDto>>
{
    public async Task<RequestResponse<StudentDto>> Handle(
        CreateStudentCommand request, 
        CancellationToken cancellationToken)
    {
        var isEmailResgistered = await mediator.Send(new IsEmailExistQuery(request.Email), cancellationToken);
        if(isEmailResgistered.Data)
            return StudentErrors.DuplicateEmail;

        var user = ApplicationUser.Create(
            request.FullName, 
            request.Email,
            UserTypes.Student,
            AccountStatus.Pending);

        var userCreationResult = await userManager.CreateAsync(user, request.Password);
        
        if (!userCreationResult.Succeeded)
        {
            var isDuplicateEmail = userCreationResult.Errors
                .Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName");

            if (isDuplicateEmail)
                return StudentErrors.DuplicateEmail;
            return StudentErrors.CreationFailure;
        }

        var assignToRoleResult = await userManager.AddToRoleAsync(user, user.UserType.ToString());
        if (!assignToRoleResult.Succeeded)
            return StudentErrors.CreationFailure;

        return new StudentDto(user.Id, user.FullName, user.Email!);

    }
}