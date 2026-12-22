using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{
    /// <summary>
    /// شناسه کسب‌وکاری موجودیت‌ها. تمام ارتباط بین Aggregateها و ماژول‌ها با این شناسه است.
    /// </summary>
    [JsonConverter(typeof(BusinessIdJsonConverter))]
    public readonly record struct BusinessId
    {
        public Guid Value { get; }

        public BusinessId(Guid value)
        {
            if (value == Guid.Empty)
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(BusinessId));

            Value = value;
        }

        public static BusinessId New() => new(Guid.NewGuid());

        public static BusinessId Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(BusinessId));

            if (!Guid.TryParse(value, out var guid))
                throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(BusinessId));

            return new BusinessId(guid);
        }

        public static bool TryParse(string? value, out BusinessId result)
        {
            if (Guid.TryParse(value, out var guid) && guid != Guid.Empty)
            {
                result = new BusinessId(guid);
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>مقدار پیش‌فرض (default) یعنی «مقداردهی نشده».</summary>
        public bool IsEmpty => Value == Guid.Empty;

        public override string ToString() => Value.ToString();
    }
}