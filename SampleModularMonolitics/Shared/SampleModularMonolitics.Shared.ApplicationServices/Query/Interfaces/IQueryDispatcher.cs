namespace SampleModularMonolitics.Shared.ApplicationServices.Query.Interfaces
{

    /// <summary>
    /// تنها نقطه ورود اجرای Queryها. پیاده‌سازی را DI تعیین می‌کند:
    /// Dispatcher اصلی + Decoratorهای اعتبارسنجی و مدیریت خطا.
    /// </summary>
    public interface IQueryDispatcher
    {
        Task<QueryResult<TData>> Execute<TQuery, TData>(TQuery query, CancellationToken cancellationToken = default)
            where TQuery : class, IQuery<TData>;
    }
}
