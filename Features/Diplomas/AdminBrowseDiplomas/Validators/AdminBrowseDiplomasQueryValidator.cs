using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Validators
{
    public class AdminBrowseDiplomasQueryValidator : AbstractValidator<AdminBrowseDiplomasQuery>
    {
        public AdminBrowseDiplomasQueryValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).WithMessage("Page Index must be greater than or equal 1");

            RuleFor(x => x.PageSize).InclusiveBetween(1, 50).WithMessage("page size must be between 1 and 50 numbers. ");

            RuleFor(x => x).Must(x => ((long)x.PageIndex - 1) * x.PageSize <= int.MaxValue)
                .WithMessage("The requested page offset is too large.");
        }
    }
}
