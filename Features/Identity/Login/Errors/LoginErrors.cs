using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Login.Errors;

public sealed class LoginErrors
{
    public static Error InvalidEmailOrPassword => 
        Error.Unauthorized("InvalidEmailOrPassword","Invalid email or password");
    public static Error InactiveAccount => 
        Error.Forbidden("InactiveAccount","please verify your email");
}
