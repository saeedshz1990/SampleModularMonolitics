namespace SampleModularMonolitics.Shared.ApplicationServices
{
    /// <summary>شناسه‌های ثابت لاگ. عددها را عوض نکنید (در سیستم‌های لاگ جست‌وجو و هشدار روی آن‌ها ساخته می‌شود).</summary>
    public static class SampleEventId
    {
        public const int PerformanceMeasurement = 1001;
        public const int DomainValidationException = 1010;
        public const int CommandValidation = 1011;
        public const int QueryValidation = 1012;
    }
}
