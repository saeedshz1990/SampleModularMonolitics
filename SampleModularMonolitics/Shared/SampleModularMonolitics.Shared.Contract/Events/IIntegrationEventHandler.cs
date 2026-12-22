namespace SampleModularMonolitics.Shared.Contract.Events
{

    /// <summary>
    /// پردازشگر یک رویداد یکپارچگی در ماژول گیرنده. حتماً Idempotent باشد:
    /// Outbox تضمین «حداقل یک‌بار» می‌دهد، پس ممکن است همان رویداد دوباره برسد (با همان EventId).
    /// </summary>
    public interface IIntegrationEventHandler<in TIntegrationEvent> where TIntegrationEvent : IIntegrationEvent
    {
        Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken);
    }

}
