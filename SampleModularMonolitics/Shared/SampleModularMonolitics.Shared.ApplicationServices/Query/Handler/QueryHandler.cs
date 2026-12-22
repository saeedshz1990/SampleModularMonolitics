using SampleModularMonolitics.Shared.ApplicationServices.Common;
using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query.Handler
{
    /// <summary>
    /// پایه Handlerهای Query. هیچ حالتی در Handler نگه داشته نمی‌شود؛ هر فراخوانی نتیجه تازه می‌سازد.
    /// </summary>
    public abstract class QueryHandler<TQuery, TData> : IQueryHandler<TQuery, TData>
        where TQuery : class, IQuery<TData>
    {
        public abstract Task<QueryResult<TData>> Handle(TQuery query, CancellationToken cancellationToken);

        protected static QueryResult<TData> Ok(TData data) =>
            QueryResult<TData>.Success(data);

        protected static QueryResult<TData> NotFound(string message) =>
            QueryResult<TData>.Failure(ApplicationServiceStatus.NotFound, message);

        protected static QueryResult<TData> Failure(ApplicationServiceStatus status, string message) =>
            QueryResult<TData>.Failure(status, message);

        /// <summary>اگر داده null بود NotFound، وگرنه Ok.</summary>
        protected static QueryResult<TData> OkOrNotFound(TData? data, string notFoundMessage) =>
            data is null ? NotFound(notFoundMessage) : Ok(data);
    }
}
