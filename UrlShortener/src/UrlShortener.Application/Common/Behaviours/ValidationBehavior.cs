using FluentValidation;
using MediatR;

namespace UrlShortener.Application.Common.Behaviours;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next, 
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var validationContext = new ValidationContext<TRequest>(request);

        var validationTasks = validators
            .Select(v => v.ValidateAsync(validationContext, cancellationToken));

        var validationResults = await Task.WhenAll(validationTasks);

        var validationFailures = validationResults
            .Where(result => result.Errors.Count != 0)
            .SelectMany(result => result.Errors)
            .ToList();

        if (validationFailures.Count != 0)
            throw new ValidationException(validationFailures);

        return await next();
    }
}