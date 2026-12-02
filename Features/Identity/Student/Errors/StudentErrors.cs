using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.Student.Errors
{
    public class StudentErrors
    {
        public static Error DuplicateEmail =>
            new("Email.Duplicate", "Email already exist", ErrorType.Conflict, "email");
        public static Error CreationFailure =>
            new("StudentCreationFailure", "Failed to create student account", ErrorType.Failure);
    }
}
