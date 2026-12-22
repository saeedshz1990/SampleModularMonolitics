namespace SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces
{

    /// <summary>Query صفحه‌بندی‌شده. پیاده‌سازی آماده: PageQuery&lt;TData&gt;.</summary>
    public interface IPageQuery<TData> : IQuery<TData>
    {
        int PageNumber { get; }
        int PageSize { get; }
        int SkipCount { get; }
        bool NeedTotalCount { get; }

        /// <summary>
        /// نام فیلد مرتب‌سازی. مقدار از کاربر می‌آید؛ Handler فقط باید آن را با یک لیست مجاز
        /// (Allow-list) تطبیق دهد و هرگز مستقیم در SQL یا Dynamic LINQ نگذارد.
        /// </summary>
        string SortBy { get; }

        bool SortAscending { get; }
    }
}
