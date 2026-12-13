using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.OTP.Errors;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;

namespace exam_system.Features.Identity.OTP.Queries;

public sealed record CheckValidOtpCodeQuery(Guid UserId, string Email, string PalinOtp)
    : IQuery<RequestResponse>;


public sealed class CheckValidOtpCodeQueryHandler(
    IGenericRepository<OtpCode> repository,
    IOtpHasher otpHasher) 
: IQueryHandler<CheckValidOtpCodeQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(CheckValidOtpCodeQuery request, CancellationToken cancellationToken)
    {
        var matchOtp = await repository.GetAll()
            .Where(otp => otp.UserId == request.UserId &&
                        otp.Email == request.Email &&
                        !otp.IsUsed)
            .FirstOrDefaultAsync(cancellationToken);
        if (matchOtp is null)
            return OtpErrors.InvalidOtp;

        if (matchOtp.ExpiresAt > DateTime.UtcNow)
            return OtpErrors.Expired;

        bool isValid = otpHasher.Verify(request.UserId, request.Email, request.PalinOtp, matchOtp.CodeHash);

        var otpTuble = otpHasher.Hash(request.UserId, request.Email, request.PalinOtp);
        var existingOtp = await repository.GetAll()
            .Where(otp => otp.CodeHash == otpTuble.hashedOtp && otp.ExpiresAt > DateTime.UtcNow)
            .FirstOrDefaultAsync(cancellationToken);

        throw new NotImplementedException();
    }
}