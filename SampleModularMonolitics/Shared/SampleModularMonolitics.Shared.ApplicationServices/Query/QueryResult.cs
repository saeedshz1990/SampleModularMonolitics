using SampleModularMonolitics.Shared.ApplicationServices.Common;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{

    public sealed class QueryResult<TData> : ApplicationServiceResult
    {
        private QueryResult(ApplicationServiceStatus status, IEnumerable<string>? messages, TData? data)
            : base(status, messages)
        {
            Data = data;
        }

        public TData? Data { get; }

        public static QueryResult<TData> Success(TData data) => new(ApplicationServiceStatus.Ok, null, data);

        public static QueryResult<TData> Failure(ApplicationServiceStatus status, string message) =>
            Failure(status, [message]);

        public static QueryResult<TData> Failure(ApplicationServiceStatus status, IEnumerable<string> messages)
        {
            EnsureIsFailure(status);
            return new(status, messages, default);
        }
    }
}
