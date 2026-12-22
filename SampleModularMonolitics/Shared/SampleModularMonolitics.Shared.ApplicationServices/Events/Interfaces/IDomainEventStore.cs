using SampleModularMonolitics.Shared.Domain.Events;

namespace SampleModularMonolitics.Shared.ApplicationServices.Events.Interfaces
{
    /// <summary>
    /// در صورت نیاز به ذخیره و بازیابی eventها از این اینترفیس استفاده می‌شود.
    /// </summary>
    public interface IDomainEventStore
    {
        void Save<TEvent>(string aggregateName, string aggregateId, IEnumerable<TEvent> events) where TEvent : IDomainEvent;
        Task SaveAsync<TEvent>(string aggregateName, string aggregateId, IEnumerable<TEvent> events) where TEvent : IDomainEvent;
    }

}
