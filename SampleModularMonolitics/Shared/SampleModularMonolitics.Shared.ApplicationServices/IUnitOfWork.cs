namespace SampleModularMonolitics.Shared.ApplicationServices
{

    /// <summary>
    /// واحد کار: همه تغییرات یک Use Case با هم و در یک تراکنش ذخیره می‌شوند یا هیچ‌کدام.
    ///
    /// قرارداد پیاده‌سازی (در Infrastructure هر ماژول):
    /// 1. رویدادهای دامنه Aggregateهای تغییرکرده جمع می‌شوند و قبل از ذخیره، در همان تراکنش منتشر می‌شوند
    ///    (IEventDispatcher)؛ تا رویدادی که Handler تازه بسازد هم پردازش شود (تکرار تا تمام‌شدن).
    /// 2. Integration Eventها (برای ماژول‌های دیگر) در جدول Outbox و در همان تراکنش نوشته می‌شوند و
    ///    بعد از Commit توسط پردازشگر پس‌زمینه ارسال می‌شوند، نه وسط تراکنش.
    /// 3. تغییر هم‌زمان (RowVersion) و داده تکراری به استثنای مشخص تبدیل می‌شوند (نه خطای خام دیتابیس).
    ///
    /// هر ماژول DbContext خودش را دارد؛ پس هر ماژول یک اینترفیس مخصوص خودش می‌سازد
    /// (مثلاً IPayrollUnitOfWork : IUnitOfWork) و Handlerها همان را می‌گیرند، نه IUnitOfWork عمومی را.
    /// </summary>
    public interface IUnitOfWork
    {
        Task<int> CommitAsync(CancellationToken cancellationToken = default);
    }
}
