using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Student.Errors
{
    public class StudentErrors
    {
        public static Error DuplicateEmail =>
            new("Email.Duplicate", "Email already exist", ErrorType.Conflict, "email");
        public static Error CreationFailure =>
            new("StudentCreationFailure", "Failed to create student account", ErrorType.Failure);

        public static Error StudentNotFound =>
            Error.NotFound("EmailNotFound", "there is no student with this email");
    }
}
