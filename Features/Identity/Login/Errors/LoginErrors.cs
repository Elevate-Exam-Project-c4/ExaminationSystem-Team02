using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Login.Errors;

public sealed class LoginErrors
{
    public static Error InvalidEmailOrPassword => 
        new("InvalidEmailOrPassword","Invalid email or password", ErrorType.Validation);
    public static Error InactiveAccount => 
        new("InactiveAccount","please verify your email", ErrorType.Validation);

    public static Error LockedoutAccount=>
        new("LockedoutAccount", "please try again later", ErrorType.Validation);
}
