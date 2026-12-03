using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Register.Errors;

public class RegisterErrors
{
    public static Error Failure =>
        new("Register.Fail", "Can't create user account.", ErrorType.Failure);

}
