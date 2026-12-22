namespace SampleModularMonolitics.Shared.Domain.Enums
{

    /// <summary>
    /// نوع شخص. عمداً از ۱ شروع می‌شود تا مقدار پیش‌فرض (۰) «مقداردهی‌نشده» تشخیص داده شود.
    /// عددها هرگز عوض یا حذف نشوند.
    /// </summary>
    public enum PersonType
    {
        /// <summary>شخص حقیقی (کد ملی).</summary>
        Natural = 1,

        /// <summary>شخص حقوقی (شناسه ملی).</summary>
        Legal = 2,
    }

}
