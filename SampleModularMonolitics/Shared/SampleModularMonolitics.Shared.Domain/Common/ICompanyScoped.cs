namespace SampleModularMonolitics.Shared.Domain.Common
{
    /// <summary>
    /// موجودیتی که متعلق به یک شرکت است (حسابداری، حقوق).
    /// موجودیت خودش پیاده می‌کند: public Guid CompanyId { get; private set; }
    /// مقدار آن را Interceptor در Infrastructure پر می‌کند، نه کد دامنه.
    /// </summary>
    public interface ICompanyScoped
    {
        Guid CompanyId { get; }
    }
}
