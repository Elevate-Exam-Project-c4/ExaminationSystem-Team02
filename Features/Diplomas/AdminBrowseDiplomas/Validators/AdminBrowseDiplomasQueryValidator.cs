using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Validators
{
    public class AdminBrowseDiplomasQueryValidator : AbstractValidator<AdminBrowseDiplomasQuery>
    {
        public AdminBrowseDiplomasQueryValidator()
        {
            RuleFor(d=>d.PageIndex).GreaterThanOrEqualTo(1);

            RuleFor(d => d.PageSize).InclusiveBetween(1, 50);
        }
    }
}
