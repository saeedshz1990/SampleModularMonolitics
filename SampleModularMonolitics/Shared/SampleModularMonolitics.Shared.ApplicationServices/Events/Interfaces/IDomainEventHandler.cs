using SampleModularMonolitics.Shared.Domain.Events;

namespace SampleModularMonolitics.Shared.ApplicationServices.Events.Interfaces
{

    /// <summary>
    /// پردازشگر یک رویداد دامنه. چند Handler برای یک رویداد مجاز است، ولی به ترتیب اجرای آن‌ها تکیه نکنید.
    /// Handler باید Idempotent باشد (اجرای دوباره با همان EventId نباید اثر تکراری بگذارد).
    /// </summary>
    public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : IDomainEvent
    {
        Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
    }
}
