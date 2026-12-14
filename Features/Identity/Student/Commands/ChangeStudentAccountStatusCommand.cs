using exam_system.Common.Enums.Account;
using exam_system.Common.Enums.User;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Student.Errors;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Student.Commands;

public sealed record ChangeStudentAccountStatusCommand(string StudentEmail)
    : ICommand<RequestResponse>;

public sealed class ChangeStudentAccountStatusCommandHandler ( UserManager<ApplicationUser> userManager ) 
    : ICommandHandler<ChangeStudentAccountStatusCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(ChangeStudentAccountStatusCommand request, CancellationToken cancellationToken)
    {
        var student = await userManager.FindByEmailAsync(request.StudentEmail);
        if (student is null ||
            student.IsDeleted ||
            student.UserType != UserTypes.Student ||
            student.Status != AccountStatus.Pending)
            return StudentErrors.StudentNotFound;

        student.Status = AccountStatus.Active;
        student.EmailConfirmed = true;
        return RequestResponse.Ok();
    }
}