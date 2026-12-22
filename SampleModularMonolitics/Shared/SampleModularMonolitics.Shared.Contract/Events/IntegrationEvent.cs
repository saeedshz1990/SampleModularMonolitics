using System;
using System.Collections.Generic;
using System.Text;

namespace SampleModularMonolitics.Shared.Contract.Events
{

    /// <summary>
    /// پایه رویدادهای یکپارچگی. مثال:
    /// public sealed record PayrollApproved(Guid TenantId, Guid CompanyId, Guid PayrollId, decimal TotalAmount, string CurrencyCode)
    ///     : IntegrationEvent(TenantId, CompanyId);
    /// </summary>
    public abstract record IntegrationEvent(Guid TenantId, Guid? CompanyId = null) : IIntegrationEvent
    {
        public Guid EventId { get; init; } = Guid.CreateVersion7();

        public DateTimeOffset OccurredOn { get; init; } = TimeProvider.System.GetUtcNow();
    }
}
