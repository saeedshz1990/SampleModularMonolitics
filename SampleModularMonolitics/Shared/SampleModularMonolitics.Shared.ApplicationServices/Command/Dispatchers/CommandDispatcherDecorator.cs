using SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces;
using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Dispatchers
{
    /// <summary>
    /// پایه Decoratorهای Dispatcher. Dispatcher بعدی در سازنده داده می‌شود و تغییر نمی‌کند؛
    /// ترتیب زنجیره یک‌جا در ثبت DI نوشته می‌شود (بدون Order و Setter).
    /// </summary>
    public abstract class CommandDispatcherDecorator(ICommandDispatcher inner) : ICommandDispatcher
    {
        protected ICommandDispatcher Inner { get; } = inner;

        public abstract Task<CommandResult> Send<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand;

        public abstract Task<CommandResult<TData>> Send<TCommand, TData>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : class, ICommand<TData>;
    }
}
