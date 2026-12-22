namespace SampleModularMonolitics.Shared.ApplicationServices.Common
{

    /// <summary>
    /// هویت و دامنه دسترسی درخواست جاری. تنها منبع TenantId، CompanyId و UserId در کل برنامه است؛
    /// این مقدارها هرگز از ورودی کلاینت (بدنه درخواست، Query String، هدر دلخواه) خوانده نمی‌شوند،
    /// فقط از توکن یا نشست احراز هویت‌شده.
    ///
    /// بسته‌بودن به‌صورت پیش‌فرض (Fail-Closed): اگر مقداری مشخص نباشد null برمی‌گردد و
    /// Infrastructure در این حالت هیچ داده‌ای را نشان نمی‌دهد (نه همه داده‌ها را).
    /// برای کارهای پس‌زمینه (Outbox و ...) Infrastructure یک پیاده‌سازی «سیستمی» با Tenant مشخص می‌سازد.
    /// </summary>
    public interface ICurrentUserContext
    {
        bool IsAuthenticated { get; }

        Guid? UserId { get; }

        /// <summary>دفتر حسابداری / مشتری نرم‌افزار.</summary>
        Guid? TenantId { get; }

        /// <summary>شرکتی که کاربر الان روی آن کار می‌کند؛ برای ماژول‌های بدون مفهوم شرکت (مثل CRM) لازم نیست.</summary>
        Guid? CompanyId { get; }

        /// <param name="permission">نام مجوز، مثلاً "payroll.approve" (ثابت‌های مجوز در هر ماژول تعریف می‌شود).</param>
        bool HasPermission(string permission);
    }

}
