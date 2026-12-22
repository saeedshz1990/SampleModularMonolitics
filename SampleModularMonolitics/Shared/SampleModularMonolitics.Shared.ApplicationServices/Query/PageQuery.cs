using SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces;

namespace SampleModularMonolitics.Shared.ApplicationServices.Query
{

    /// <summary>
    /// پایه Queryهای صفحه‌بندی‌شده. مقدارهای نامعتبر خودکار اصلاح می‌شوند
    /// (صفحه حداقل ۱، اندازه صفحه بین ۱ و MaxPageSize) تا درخواستی با PageSize میلیونی سرور را نخواباند.
    /// مثال: public sealed record GetPayrollsQuery : PageQuery&lt;PagedData&lt;PayrollDto&gt;&gt;;
    /// </summary>
    public abstract record PageQuery<TData> : IPageQuery<TData>
    {
        public const int MaxPageSize = 200;

        private readonly int _pageNumber = 1;
        private readonly int _pageSize = 10;

        public int PageNumber
        {
            get => _pageNumber;
            init => _pageNumber = Math.Max(1, value);
        }

        public int PageSize
        {
            get => _pageSize;
            init => _pageSize = Math.Clamp(value, 1, MaxPageSize);
        }

        public int SkipCount => (int)Math.Min((long)(PageNumber - 1) * PageSize, int.MaxValue);

        public bool NeedTotalCount { get; init; }

        public string SortBy { get; init; } = "Id";

        public bool SortAscending { get; init; }
    }
}
