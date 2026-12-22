using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;
using System.Diagnostics;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query.Dispatchers
{
    /// <summary>
    /// Handler مناسب هر Query را پیدا و اجرا می‌کند. هیچ حالتی نگه نمی‌دارد؛ ثبت آن در DI به‌صورت Scoped.
    /// داده داخل Query (فیلتر، کد ملی و ...) هرگز لاگ نمی‌شود؛ فقط نام نوع و زمان اجرا.
    /// </summary>
    public sealed class QueryDispatcher(IServiceProvider serviceProvider, ILogger<QueryDispatcher> logger) : IQueryDispatcher
    {
        public async Task<QueryResult<TData>> Execute<TQuery, TData>(TQuery query, CancellationToken cancellationToken = default)
            where TQuery : class, IQuery<TData>
        {
            ArgumentNullException.ThrowIfNull(query);

            var startedAt = Stopwatch.GetTimestamp();
            try
            {
                var handler = serviceProvider.GetService<IQueryHandler<TQuery, TData>>()
                    ?? throw new InvalidOperationException(
                        $"No query handler is registered for {typeof(TQuery).FullName}.");

                return await handler.Handle(query, cancellationToken);
            }
            finally
            {
                logger.LogInformation(SampleEventId.PerformanceMeasurement,
                    "Query {QueryType} took {ElapsedMilliseconds} ms",
                    typeof(TQuery).Name, Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
            }
        }
    }
}
