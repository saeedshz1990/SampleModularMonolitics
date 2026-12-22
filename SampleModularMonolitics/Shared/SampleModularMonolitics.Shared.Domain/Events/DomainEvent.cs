using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.Shared.Domain.Events
{

    /// <summary>
    /// پایه رویدادهای دامنه. هر رویداد یک record است، مثال:
    /// public sealed record PayrollApproved(BusinessId PayrollId) : DomainEvent;
    /// </summary>
    public abstract record DomainEvent : IDomainEvent
    {
        public Guid EventId { get; init; } = Guid.CreateVersion7();

        public DateTimeOffset OccurredOn { get; init; } = TimeProvider.System.GetUtcNow();
    }
}
