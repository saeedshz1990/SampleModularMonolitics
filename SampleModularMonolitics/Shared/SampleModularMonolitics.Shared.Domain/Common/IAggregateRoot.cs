using SampleModularMonolitics.Shared.Domain.Events;
using SampleModularMonolitics.Shared.Domain.ValueObjects;

namespace SampleModularMonolitics.Shared.Domain.Common
{


    public interface IAggregateRoot
    {
        /// <summary>شناسه بیرونی Aggregate (مستقل از نوع کلید دیتابیس).</summary>
        BusinessId BusinessId { get; }

        IReadOnlyList<IDomainEvent> GetEvents();

        void ClearEvents();
    }
}
