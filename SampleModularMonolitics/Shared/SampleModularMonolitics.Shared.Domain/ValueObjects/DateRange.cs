using SampleModularMonolitics.Shared.Domain.Exceptions;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// بازه تاریخ، با هر دو سر بسته (مثلاً سال مالی یا دوره حقوق). تاریخ‌ها میلادی ذخیره می‌شوند
    /// و تبدیل به شمسی فقط هنگام نمایش انجام می‌شود.
    /// </summary>
    public sealed class DateRange : BaseValueObject<DateRange>
    {
        public DateOnly Start { get; }

        public DateOnly End { get; }

        public DateRange(DateOnly start, DateOnly end)
        {
            if (end < start)
                throw new InvalidValueObjectStateException("ValidationErrorOutOfRange", nameof(End));

            Start = start;
            End = end;
        }

        /// <summary>تعداد روزها، با احتساب روز اول و آخر.</summary>
        public int TotalDays => End.DayNumber - Start.DayNumber + 1;

        public bool Contains(DateOnly date) => date >= Start && date <= End;

        public bool Overlaps(DateRange other)
        {
            ArgumentNullException.ThrowIfNull(other);
            return Start <= other.End && other.Start <= End;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Start;
            yield return End;
        }

        public override string ToString() => $"{Start:yyyy-MM-dd} .. {End:yyyy-MM-dd}";
    }

}
