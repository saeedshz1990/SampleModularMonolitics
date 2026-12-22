using SampleModularMonolitics.Shared.Domain.Events;
using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SampleModularMonolitics.Shared.ApplicationServices.Events.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace SampleModularMonolitics.Shared.ApplicationServices.Events
{

    /// <summary>
    /// Handlerها را به‌صورت ترتیبی اجرا می‌کند. اگر یکی استثنا بدهد، بقیه اجرا نمی‌شوند و استثنا بالا می‌رود
    /// (شکست بی‌صدا ممنوع است). ثبت در DI به‌صورت Scoped. داده رویداد هرگز لاگ نمی‌شود.
    /// </summary>
    public sealed class EventDispatcher(IServiceProvider serviceProvider, ILogger<EventDispatcher> logger)
        : IEventDispatcher
    {
        // برای هر نوع رویداد، Reflection فقط یک‌بار انجام می‌شود.
        private static readonly ConcurrentDictionary<Type, EventHandlerInvoker> Invokers = new();

        public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            var eventType = domainEvent.GetType();
            var invoker = Invokers.GetOrAdd(eventType, static type =>
                (EventHandlerInvoker)Activator.CreateInstance(typeof(EventHandlerInvoker<>).MakeGenericType(type))!);

            var startedAt = Stopwatch.GetTimestamp();
            var handlerCount = await invoker.InvokeAsync(domainEvent, serviceProvider, cancellationToken);

            logger.LogDebug(SampleEventId.PerformanceMeasurement,
                "Event {EventType} handled by {HandlerCount} handler(s) in {ElapsedMilliseconds} ms",
                eventType.Name, handlerCount, Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
        }

        public async Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(domainEvents);

            foreach (var domainEvent in domainEvents)
                await PublishAsync(domainEvent, cancellationToken);
        }

        private abstract class EventHandlerInvoker
        {
            public abstract Task<int> InvokeAsync(IDomainEvent domainEvent, IServiceProvider provider, CancellationToken cancellationToken);
        }

        private sealed class EventHandlerInvoker<TEvent> : EventHandlerInvoker where TEvent : IDomainEvent
        {
            public override async Task<int> InvokeAsync(IDomainEvent domainEvent, IServiceProvider provider, CancellationToken cancellationToken)
            {
                var count = 0;
                foreach (var handler in provider.GetServices<IDomainEventHandler<TEvent>>())
                {
                    count++;
                    await handler.Handle((TEvent)domainEvent, cancellationToken);
                }

                return count;
            }
        }
    }
}
