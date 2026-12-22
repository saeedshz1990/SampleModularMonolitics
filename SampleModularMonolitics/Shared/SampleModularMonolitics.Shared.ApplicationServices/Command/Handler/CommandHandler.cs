using SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces;
using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;
using SampleModularMonolitics.Shared.ApplicationServices.Common;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Handler
{

    /// <summary>
    /// پایه Handlerهای Command که داده برمی‌گردانند.
    /// هیچ حالتی (State) در Handler نگه داشته نمی‌شود؛ هر فراخوانی نتیجه تازه می‌سازد.
    /// </summary>
    public abstract class CommandHandler<TCommand, TData> : ICommandHandler<TCommand, TData>
        where TCommand : ICommand<TData>
    {
        public abstract Task<CommandResult<TData>> Handle(TCommand command, CancellationToken cancellationToken);

        protected static CommandResult<TData> Ok(TData data) =>
            CommandResult<TData>.Success(data);

        protected static CommandResult<TData> NotFound(string message) =>
            CommandResult<TData>.Failure(ApplicationServiceStatus.NotFound, message);

        protected static CommandResult<TData> Failure(ApplicationServiceStatus status, string message) =>
            CommandResult<TData>.Failure(status, message);
    }

    /// <summary>پایه Handlerهای Command که داده‌ای برنمی‌گردانند.</summary>
    public abstract class CommandHandler<TCommand> : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public abstract Task<CommandResult> Handle(TCommand command, CancellationToken cancellationToken);

        protected static CommandResult Ok() =>
            CommandResult.Success();

        protected static CommandResult NotFound(string message) =>
            CommandResult.Failure(ApplicationServiceStatus.NotFound, message);

        protected static CommandResult Failure(ApplicationServiceStatus status, string message) =>
            CommandResult.Failure(status, message);
    }
}
