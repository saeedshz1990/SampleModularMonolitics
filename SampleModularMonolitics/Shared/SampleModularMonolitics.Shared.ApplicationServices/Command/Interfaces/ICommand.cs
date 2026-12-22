namespace SampleModularMonolitics.Shared.ApplicationServices.Command.Interfaces
{
    /// <summary>درخواست تغییر وضعیت سیستم، بدون داده برگشتی.</summary>
    public interface ICommand;

    /// <summary>درخواست تغییر وضعیت سیستم، با داده برگشتی (مثلاً BusinessId موجودیت ساخته‌شده).</summary>
    public interface ICommand<TData>;
}
