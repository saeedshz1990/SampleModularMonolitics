using SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces;
using SampleModularMonolitics.Shared.ApplicationServices.Command.Result;
using SampleModularMonolitics.Shared.ApplicationServices.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Dispatchers
{
    /// <summary>
    /// استثناهای دامنه (قوانین کسب‌وکار) را به نتیجه InvalidDomainState تبدیل می‌کند.
    /// سایر استثناها (خطای سیستمی) دست‌نخورده بالا می‌روند تا Host آن‌ها را مدیریت کند.
    /// </summary>
    public sealed class CommandDispatcherDomainExceptionHandlerDecorator(
        ICommandDispatcher inner,
        IMessageTranslator? translator,
        ILogger<CommandDispatcherDomainExceptionHandlerDecorator> logger) : CommandDispatcherDecorator(inner)
    {
        public override async Task<CommandResult> Send<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Inner.Send(command, cancellationToken);
            }
            catch (DomainStateException ex)
            {
                return CommandResult.Failure(ApplicationServiceStatus.InvalidDomainState, ToMessage<TCommand>(ex));
            }
        }

        public override async Task<CommandResult<TData>> Send<TCommand, TData>(TCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Inner.Send<TCommand, TData>(command, cancellationToken);
            }
            catch (DomainStateException ex)
            {
                return CommandResult<TData>.Failure(ApplicationServiceStatus.InvalidDomainState, ToMessage<TCommand>(ex));
            }
        }

        private string ToMessage<TCommand>(DomainStateException ex)
        {
            // نقض قانون کسب‌وکار خطای سیستمی نیست؛ بدون Stack Trace و بدون داده Command لاگ می‌شود.
            logger.LogWarning(SampleEventId.DomainValidationException,
                "{CommandType} was rejected by a domain rule: {MessageKey}", typeof(TCommand).Name, ex.Message);

            var template = translator?.Translate(ex.Message) ?? ex.Message;
            return ex.FormatMessage(template);
        }
    }
}
