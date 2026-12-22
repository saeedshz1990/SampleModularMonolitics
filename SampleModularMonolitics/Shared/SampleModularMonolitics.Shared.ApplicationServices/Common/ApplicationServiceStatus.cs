namespace SampleModularMonolitics.Shared.ApplicationServices.Common
{

    /// <summary>
    /// وضعیت نتیجه یک Use Case. عددها را عوض نکنید (ممکن است در لاگ یا API ذخیره شوند)؛
    /// مقدار جدید فقط به انتها اضافه شود.
    /// </summary>
    public enum ApplicationServiceStatus
    {
        Ok = 1,
        NotFound = 2,
        ValidationError = 3,
        InvalidDomainState = 4,
        Exception = 5,

        /// <summary>کاربر مجوز این کار (یا دسترسی به این Tenant/Company) را ندارد.</summary>
        Forbidden = 6,

        /// <summary>تغییر هم‌زمان (RowVersion) یا داده تکراری.</summary>
        Conflict = 7,
    }
}
