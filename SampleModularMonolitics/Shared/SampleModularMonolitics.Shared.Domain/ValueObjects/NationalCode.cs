using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// کد ملی اشخاص حقیقی (۱۰ رقم با رقم کنترل). ارقام فارسی نرمال می‌شوند.
    /// اگر صفرهای ابتدایی افتاده باشد (۸ یا ۹ رقم، مثلاً بعد از اکسل)، با صفر پر می‌شود و بعد اعتبارسنجی می‌شود.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<NationalCode>))]
    public readonly record struct NationalCode : IStringValueObject<NationalCode>
    {
        public string Value { get; }

        public NationalCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(NationalCode));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(NationalCode));
        }

        public bool IsEmpty => Value is null;

        public static NationalCode Parse(string value) => new(value);

        public static bool TryParse(string? value, out NationalCode result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new NationalCode(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = PersianTextNormalizer.NormalizeDigits(input).Trim();
            if (v.Length is < 8 or > 10 || !v.All(char.IsAsciiDigit))
                return null;

            v = v.PadLeft(10, '0');
            if (v.Distinct().Count() == 1)
                return null;

            var sum = 0;
            for (var i = 0; i < 9; i++)
                sum += (v[i] - '0') * (10 - i);

            var remainder = sum % 11;
            var control = v[9] - '0';
            var valid = remainder < 2 ? control == remainder : control == 11 - remainder;
            return valid ? v : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
