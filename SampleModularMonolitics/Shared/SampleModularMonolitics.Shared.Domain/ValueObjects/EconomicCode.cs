using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// کد اقتصادی (برای فاکتور و سامانه مودیان). فعلاً فقط «فقط رقم، ۱۰ تا ۱۴ رقم» بررسی می‌شود
    /// چون قواعد دقیق آن را سازمان امور مالیاتی تعیین می‌کند؛ بعد از بررسی دستورالعمل جاری، سخت‌گیرانه‌ترش کنید.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<EconomicCode>))]
    public readonly record struct EconomicCode : IStringValueObject<EconomicCode>
    {
        public string Value { get; }

        public EconomicCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(EconomicCode));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(EconomicCode));
        }

        public bool IsEmpty => Value is null;

        public static EconomicCode Parse(string value) => new(value);

        public static bool TryParse(string? value, out EconomicCode result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new EconomicCode(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = PersianTextNormalizer.NormalizeDigits(input).Trim();
            return v.Length is >= 10 and <= 14 && v.All(char.IsAsciiDigit) ? v : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
