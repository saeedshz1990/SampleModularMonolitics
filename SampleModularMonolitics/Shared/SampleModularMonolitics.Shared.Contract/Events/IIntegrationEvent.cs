namespace SampleModularMonolitics.Shared.Contract.Events
{

    /// <summary>
    /// پیام بین ماژول‌ها. فقط از نوع‌های ساده (Guid، decimal، string، DateTimeOffset) ساخته می‌شود،
    /// نه ValueObject یا کلاس‌های Domain، تا ماژول گیرنده Domain ماژول فرستنده را نبیند.
    ///
    /// قواعد:
    /// - تغییرناپذیر (record) و نام به‌صورت گذشته: PayrollApproved.
    /// - فقط فیلد جدید اضافه شود؛ نام یا نوع فیلد قبلی هرگز عوض نشود (رویدادهای قدیمی در Outbox مانده‌اند).
    /// - TenantId الزامی است تا پردازشگر بتواند در Tenant درست اجرا شود.
    /// </summary>
    public interface IIntegrationEvent
    {
        /// <summary>برای جلوگیری از پردازش تکراری (Idempotency).</summary>
        Guid EventId { get; }

        DateTimeOffset OccurredOn { get; }

        Guid TenantId { get; }

        /// <summary>اگر رویداد مربوط به یک شرکت است.</summary>
        Guid? CompanyId { get; }
    }

}
