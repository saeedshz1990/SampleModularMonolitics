using SampleModularMonolitics.Shared.Domain.Events;

namespace SampleModularMonolitics.Shared.ApplicationServices.Events.Interfaces
{
    /// <summary>
    /// رویدادهای دامنه را به Handlerهایشان می‌رساند. رویداد با نوع واقعی (Runtime) مسیریابی می‌شود،
    /// پس لیستی از IDomainEvent (مثلاً AggregateRoot.GetEvents()) مستقیم قابل انتشار است.
    /// Handlerها یکی‌یکی و به‌ترتیب اجرا می‌شوند، در همان Scope و Thread منطقی فراخواننده
    /// (پس DbContext مشترک بدون خطای هم‌زمانی کار می‌کند).
    /// </summary>
    public interface IEventDispatcher
    {
        Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);

        Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
    }

}
