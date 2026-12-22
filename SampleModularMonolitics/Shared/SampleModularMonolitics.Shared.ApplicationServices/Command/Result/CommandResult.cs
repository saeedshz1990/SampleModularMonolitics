using SampleModularMonolitics.Shared.ApplicationServices.Common;

namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Result
{

    /// <summary>نتیجه Commandی که داده برنمی‌گرداند.</summary>
    public class CommandResult : ApplicationServiceResult
    {
        protected CommandResult(ApplicationServiceStatus status, IEnumerable<string>? messages)
            : base(status, messages) { }

        public static CommandResult Success() => new(ApplicationServiceStatus.Ok, null);

        public static CommandResult Failure(ApplicationServiceStatus status, string message) =>
            Failure(status, [message]);

        public static CommandResult Failure(ApplicationServiceStatus status, IEnumerable<string> messages)
        {
            EnsureIsFailure(status);
            return new(status, messages);
        }
    }

    /// <summary>نتیجه Commandی که داده برمی‌گرداند (مثلاً BusinessId موجودیت ساخته‌شده).</summary>
    public class CommandResult<TData> : CommandResult
    {
        private CommandResult(ApplicationServiceStatus status, IEnumerable<string>? messages, TData? data)
            : base(status, messages)
        {
            Data = data;
        }

        public TData? Data { get; }

        public static CommandResult<TData> Success(TData data) => new(ApplicationServiceStatus.Ok, null, data);

        public static new CommandResult<TData> Failure(ApplicationServiceStatus status, string message) =>
            Failure(status, [message]);

        public static new CommandResult<TData> Failure(ApplicationServiceStatus status, IEnumerable<string> messages)
        {
            EnsureIsFailure(status);
            return new(status, messages, default);
        }
    }
}
