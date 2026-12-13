using exam_system.Common.Abstractions;
using exam_system.Common.Enums.Otp;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.OTP.Errors;
using exam_system.Features.Identity.VerifyEmailOtp.Dto;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.OTP.Commands;

public sealed record CheckValidOtpCodeCommand(string Email, string PalinOtp)
    : ICommand<RequestResponse<ValidOtpCodeOutcomeDto>>;


public sealed class CheckValidOtpCodeCommandHandler(
    IGenericRepository<OtpCode> repository,
    IOtpHasher otpHasher) 
: ICommandHandler<CheckValidOtpCodeCommand, RequestResponse<ValidOtpCodeOutcomeDto>>
{
    public async Task<RequestResponse<ValidOtpCodeOutcomeDto>> Handle(
        CheckValidOtpCodeCommand request, 
        CancellationToken cancellationToken)
    {
        var matchOtp = await repository.GetAll()
            .Where(otp => otp.Email == request.Email && otp.Purpose == OtpPurpose.EmailVerification)
            .OrderByDescending(otp => otp.CreatedAt)
            .ThenByDescending(otp => otp.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (matchOtp is null || matchOtp.IsUsed)
            return OtpErrors.InvalidOtp;

        if (matchOtp.AttemptCount < 5)
            matchOtp.AttemptCount++; // increase the attempts count of the otp code neither is valid or not
        else
            return OtpErrors.InvalidOtp with { Description = "code is locked please request a new one." };
        
        if (matchOtp.ExpiresAt < DateTime.UtcNow)
            return OtpErrors.Expired;

        bool isValid = otpHasher.Verify(request.PalinOtp, matchOtp.CodeHash);
        if (!isValid)
            return OtpErrors.InvalidOtp;

        // now the otp is valid 
        matchOtp.IsUsed = true;
        return new ValidOtpCodeOutcomeDto(matchOtp.Id, matchOtp.Email);
    }
}