using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using FluentValidation;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Validators
{
    public class StudentBrowseDiplomasQueryValidator : AbstractValidator<StudentBrowseDiplomasQuery>
    {
        public StudentBrowseDiplomasQueryValidator()
        {
            RuleFor(d => d.PageIndex).GreaterThanOrEqualTo(1).WithMessage("page index must be greater than or equal 1. ");

            RuleFor(d => d.PageSize).InclusiveBetween(1, 50).WithMessage("page size must be between 1 and 50 characters. ");

            RuleFor(d=>d.StudentId).NotEmpty().WithMessage("Student Id is required. ");
        }
    }
}
