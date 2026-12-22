using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces
{
    public interface ICommandHandler<TCommand, TData> where TCommand : ICommand<TData>
    {
        Task<CommandResult<TData>> Handle(TCommand command, CancellationToken cancellationToken);
    }

    public interface ICommandHandler<TCommand> where TCommand : ICommand
    {
        Task<CommandResult> Handle(TCommand command, CancellationToken cancellationToken);
    }
}
