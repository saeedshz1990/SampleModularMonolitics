using SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces;
using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;
using SampleModularMonolitics.Shared.ApplicationServices.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation.Results;
using FluentValidation;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Dispatchers
{
    /// <summary>
    /// قبل از اجرای Handler، همه Validatorهای ثبت‌شده برای Command را (به‌صورت async) اجرا می‌کند.
    /// اگر خطایی بود، نتیجه ValidationError برمی‌گردد و Handler اجرا نمی‌شود.
    /// مقدار فیلدها هرگز لاگ نمی‌شود؛ فقط نام Command، تعداد خطا و نام فیلدها.
    /// </summary>
    public sealed class CommandDispatcherValidationDecorator(
        ICommandDispatcher inner,
        IServiceProvider serviceProvider,
        ILogger<CommandDispatcherValidationDecorator> logger) : CommandDispatcherDecorator(inner)
    {
        public override async Task<CommandResult> Send<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        {
            var errors = await ValidateAsync(command, cancellationToken);
            if (errors.Count > 0)
                return CommandResult.Failure(ApplicationServiceStatus.ValidationError, errors);

            return await Inner.Send(command, cancellationToken);
        }

        public override async Task<CommandResult<TData>> Send<TCommand, TData>(TCommand command, CancellationToken cancellationToken = default)
        {
            var errors = await ValidateAsync(command, cancellationToken);
            if (errors.Count > 0)
                return CommandResult<TData>.Failure(ApplicationServiceStatus.ValidationError, errors);

            return await Inner.Send<TCommand, TData>(command, cancellationToken);
        }

        private async Task<IReadOnlyList<string>> ValidateAsync<TCommand>(TCommand command, CancellationToken cancellationToken)
            where TCommand : class
        {
            ArgumentNullException.ThrowIfNull(command);

            var validators = serviceProvider.GetServices<IValidator<TCommand>>().ToArray();
            if (validators.Length == 0)
            {
                logger.LogDebug(SampleEventId.CommandValidation, "No validator is registered for {CommandType}", typeof(TCommand).Name);
                return [];
            }

            var failures = new List<ValidationFailure>();
            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(command, cancellationToken);
                failures.AddRange(result.Errors);
            }

            if (failures.Count == 0)
                return [];

            logger.LogInformation(SampleEventId.CommandValidation,
                "Validation of {CommandType} failed with {ErrorCount} error(s) on {PropertyNames}",
                typeof(TCommand).Name, failures.Count, failures.Select(f => f.PropertyName).Distinct().ToArray());

            return failures.Select(f => f.ErrorMessage).Distinct().ToArray();
        }
    }
}
