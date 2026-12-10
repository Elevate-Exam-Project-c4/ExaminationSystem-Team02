using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using FluentValidation;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Validators
{
    public class StudentBrowseDiplomasQueryValidator : AbstractValidator<StudentBrowseDiplomasQuery>
    {
        public StudentBrowseDiplomasQueryValidator()
        {
            RuleFor(d=>d.StudentId).NotEmpty().WithMessage("Student Id is required. ");

            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).WithMessage("page index must be greater than or equal 1. ");

            RuleFor(x => x.PageSize).InclusiveBetween(1, 50).WithMessage("page size must be between 1 and 50 numbers. ");

            RuleFor(x => x).Must(x => ((long)x.PageIndex - 1) * x.PageSize <= int.MaxValue)
                .WithMessage("The requested page offset is too large.");
        }
    }
}
