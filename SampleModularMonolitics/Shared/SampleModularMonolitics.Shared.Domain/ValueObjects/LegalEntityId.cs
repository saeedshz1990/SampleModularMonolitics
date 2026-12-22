using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// شناسه ملی اشخاص حقوقی (۱۱ رقم با رقم کنترل). ارقام فارسی نرمال می‌شوند.
    /// الگوریتم رقم کنترل را قبل از اتکا، با چند شناسه واقعی آزمایش کنید.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<LegalEntityId>))]
    public readonly record struct LegalEntityId : IStringValueObject<LegalEntityId>
    {
        private static readonly int[] Coefficients = [29, 27, 23, 19, 17, 29, 27, 23, 19, 17];

        public string Value { get; }

        public LegalEntityId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(LegalEntityId));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(LegalEntityId));
        }

        public bool IsEmpty => Value is null;

        public static LegalEntityId Parse(string value) => new(value);

        public static bool TryParse(string? value, out LegalEntityId result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new LegalEntityId(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = PersianTextNormalizer.NormalizeDigits(input).Trim();
            if (v.Length != 11 || !v.All(char.IsAsciiDigit))
                return null;

            var shift = (v[9] - '0') + 2;
            var sum = 0;
            for (var i = 0; i < 10; i++)
                sum += ((v[i] - '0') + shift) * Coefficients[i];

            var remainder = sum % 11;
            if (remainder == 10)
                remainder = 0;

            return remainder == v[10] - '0' ? v : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
