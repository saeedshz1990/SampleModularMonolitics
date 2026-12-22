using SampleModularMonolitics.Shared.ApplicationServices.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{

    /// <summary>
    /// استثناهای دامنه (مثلاً BusinessId نامعتبر در ورودی) را به نتیجه InvalidDomainState تبدیل می‌کند.
    /// سایر استثناها (خطای سیستمی) دست‌نخورده بالا می‌روند تا Host آن‌ها را مدیریت کند.
    /// </summary>
    public sealed class QueryDispatcherDomainExceptionHandlerDecorator(
        IQueryDispatcher inner,
        IMessageTranslator? translator,
        ILogger<QueryDispatcherDomainExceptionHandlerDecorator> logger) : QueryDispatcherDecorator(inner)
    {
        public override async Task<QueryResult<TData>> Execute<TQuery, TData>(TQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Inner.Execute<TQuery, TData>(query, cancellationToken);
            }
            catch (DomainStateException ex)
            {
                logger.LogWarning(SampleEventId.DomainValidationException,
                    "{QueryType} was rejected by a domain rule: {MessageKey}", typeof(TQuery).Name, ex.Message);

                var template = translator?.Translate(ex.Message) ?? ex.Message;
                return QueryResult<TData>.Failure(ApplicationServiceStatus.InvalidDomainState, ex.FormatMessage(template));
            }
        }
    }
}
