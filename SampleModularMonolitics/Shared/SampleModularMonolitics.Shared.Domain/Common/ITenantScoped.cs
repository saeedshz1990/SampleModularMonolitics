namespace SampleModularMonolitics.Shared.Domain.Common
{
    /// <summary>موجودیتی که متعلق به یک Tenant (دفتر حسابداری / مشتری نرم‌افزار) است.</summary>
    public interface ITenantScoped
    {
        Guid TenantId { get; }
    }
}
