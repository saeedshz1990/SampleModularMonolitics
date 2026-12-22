using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces
{
    /// <summary>
    /// تنها نقطه ورود اجرای Commandها. پیاده‌سازی را DI تعیین می‌کند:
    /// Dispatcher اصلی + Decoratorهای اعتبارسنجی و مدیریت خطا.
    /// </summary>
    public interface ICommandDispatcher
    {
        Task<CommandResult> Send<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand;

        Task<CommandResult<TData>> Send<TCommand, TData>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand<TData>;
    }
}
