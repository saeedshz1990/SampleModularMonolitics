using SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces;
using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Dispatchers
{
    /// <summary>
    /// Handler مناسب هر Command را پیدا و اجرا می‌کند. هیچ حالتی نگه نمی‌دارد؛ ثبت آن در DI به‌صورت Scoped.
    /// داده داخل Command (مبلغ، کد ملی و ...) هرگز لاگ نمی‌شود؛ فقط نام نوع و زمان اجرا.
    /// </summary>
    public sealed class CommandDispatcher(IServiceProvider serviceProvider, ILogger<CommandDispatcher> logger)
        : ICommandDispatcher
    {
        public async Task<CommandResult> Send<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand
        {
            ArgumentNullException.ThrowIfNull(command);

            var startedAt = Stopwatch.GetTimestamp();
            try
            {
                var handler = serviceProvider.GetService<ICommandHandler<TCommand>>()
                    ?? throw new InvalidOperationException(
                        $"No command handler is registered for {typeof(TCommand).FullName}.");

                return await handler.Handle(command, cancellationToken);
            }
            finally
            {
                LogElapsed(typeof(TCommand), startedAt);
            }
        }

        public async Task<CommandResult<TData>> Send<TCommand, TData>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand<TData>
        {
            ArgumentNullException.ThrowIfNull(command);

            var startedAt = Stopwatch.GetTimestamp();
            try
            {
                var handler = serviceProvider.GetService<ICommandHandler<TCommand, TData>>()
                    ?? throw new InvalidOperationException(
                        $"No command handler is registered for {typeof(TCommand).FullName}.");

                return await handler.Handle(command, cancellationToken);
            }
            finally
            {
                LogElapsed(typeof(TCommand), startedAt);
            }
        }

        private void LogElapsed(Type commandType, long startedAt) =>
            logger.LogInformation(SampleEventId.PerformanceMeasurement,
                "Command {CommandType} took {ElapsedMilliseconds} ms",
                commandType.Name, Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
    }
}
