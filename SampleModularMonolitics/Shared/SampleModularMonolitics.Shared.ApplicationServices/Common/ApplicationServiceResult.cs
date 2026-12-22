namespace SampleModularMonolitics.Shared.ApplicationServices.Common
{

    /// <summary>
    /// پایه نتیجه Use Caseها. تغییرناپذیر است: بعد از ساخته شدن نه وضعیت عوض می‌شود نه پیام‌ها،
    /// پس بین درخواست‌ها و Decoratorها هیچ حالت مشترکی نمی‌ماند.
    /// </summary>
    public abstract class ApplicationServiceResult : IApplicationServiceResult
    {
        protected ApplicationServiceResult(ApplicationServiceStatus status, IEnumerable<string>? messages)
        {
            Status = status;
            Messages = messages is null ? [] : messages.ToArray();
        }

        public ApplicationServiceStatus Status { get; }

        public IReadOnlyList<string> Messages { get; }

        public bool IsSuccess => Status == ApplicationServiceStatus.Ok;

        /// <summary>Failure با وضعیت Ok بی‌معناست.</summary>
        protected static void EnsureIsFailure(ApplicationServiceStatus status)
        {
            if (status == ApplicationServiceStatus.Ok)
                throw new ArgumentException("A failure result cannot have the Ok status.", nameof(status));
        }
    }
}
