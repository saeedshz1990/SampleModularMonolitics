using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SampleModularMonolitics.Shared.ApplicationServices.Common;
using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{

    /// <summary>
    /// قبل از اجرای Handler، همه Validatorهای ثبت‌شده برای Query را (به‌صورت async) اجرا می‌کند.
    /// مقدار فیلدها هرگز لاگ نمی‌شود؛ فقط نام Query، تعداد خطا و نام فیلدها.
    /// </summary>
    public sealed class QueryDispatcherValidationDecorator(
        IQueryDispatcher inner,
        IServiceProvider serviceProvider,
        ILogger<QueryDispatcherValidationDecorator> logger) : QueryDispatcherDecorator(inner)
    {
        public override async Task<QueryResult<TData>> Execute<TQuery, TData>(TQuery query, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var validators = serviceProvider.GetServices<IValidator<TQuery>>().ToArray();
            if (validators.Length == 0)
            {
                logger.LogDebug(SampleEventId.QueryValidation, "No validator is registered for {QueryType}", typeof(TQuery).Name);
                return await Inner.Execute<TQuery, TData>(query, cancellationToken);
            }

            var failures = new List<ValidationFailure>();
            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(query, cancellationToken);
                failures.AddRange(result.Errors);
            }

            if (failures.Count == 0)
                return await Inner.Execute<TQuery, TData>(query, cancellationToken);

            logger.LogInformation(SampleEventId.QueryValidation,
                "Validation of {QueryType} failed with {ErrorCount} error(s) on {PropertyNames}",
                typeof(TQuery).Name, failures.Count, failures.Select(f => f.PropertyName).Distinct().ToArray());

            return QueryResult<TData>.Failure(
                ApplicationServiceStatus.ValidationError,
                failures.Select(f => f.ErrorMessage).Distinct().ToArray());
        }
    }
}
