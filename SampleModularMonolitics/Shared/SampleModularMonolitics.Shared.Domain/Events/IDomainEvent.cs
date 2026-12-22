namespace SampleModularMonolitics.Shared.Domain.Events
{
    public interface IDomainEvent
    {

        /// <summary>
        /// رویداد دامنه: چیزی که در گذشته اتفاق افتاده (مثلاً «حقوق تأیید شد»).
        /// نام رویداد باید گذشته باشد و محتوایش تغییرناپذیر.
        /// EventId برای جلوگیری از پردازش تکراری (Idempotency) و Outbox است.
        /// </summary>
        public interface IDomainEvent
        {
            Guid EventId { get; }
            DateTimeOffset OccurredOn { get; }
        }
    }
}
