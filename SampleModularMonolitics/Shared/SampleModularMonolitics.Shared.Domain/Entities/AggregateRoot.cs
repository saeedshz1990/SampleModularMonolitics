using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Events;
using System.Reflection;

namespace SampleModularMonolitics.Shared.Domain.Entities
{

    /// <summary>
    /// ریشه Aggregate: تنها نقطه ورود برای تغییر داده‌های Aggregate و تنها نوعی که Repository دارد.
    /// رویدادهای دامنه را نگه می‌دارد تا بعد از ذخیره موفق منتشر شوند. (بدون Event Sourcing و بدون Reflection)
    /// نکته EF: لیست رویدادها یک فیلد خصوصی بدون Property است و در دیتابیس نگاشت نمی‌شود.
    /// </summary>
    public abstract class AggregateRoot<TKey> : BaseEntity<TKey>, IAggregateRoot where TKey : struct, IEquatable<TKey>
    {
        private readonly List<IDomainEvent> _domainEvents = [];

        protected AggregateRoot() { }

        protected AggregateRoot(TKey id) : base(id) { }

        protected void Raise(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            _domainEvents.Add(domainEvent);
        }

        public IReadOnlyList<IDomainEvent> GetEvents() => _domainEvents.AsReadOnly();

        public void ClearEvents() => _domainEvents.Clear();
    }

    /// <summary>میان‌بر برای AggregateRoot با کلید long که دیتابیس می‌سازد.</summary>
    public abstract class AggregateRoot : AggregateRoot<long>
    {
        protected AggregateRoot() { }
    }
}
