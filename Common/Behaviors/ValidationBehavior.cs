using FluentValidation;
using MediatR;
using exam_system.Shared.RequestResponseResult;

namespace exam_system.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : RequestResponse, IRequestResponse<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            var errors = new List<Error>();

            foreach (var validator in _validators)
            {
                var result = await validator.ValidateAsync(
                    context, cancellationToken);

                errors.AddRange(
                    result.Errors.Select(error =>
                        Error.Validation(
                            error.ErrorCode,
                            error.ErrorMessage,
                            error.PropertyName)));
            }

            if (errors.Count > 0)
                return TResponse.Fail(errors.ToArray());

            return await next();
        }
    }
}