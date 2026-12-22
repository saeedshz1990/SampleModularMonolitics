using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// کد سه‌حرفی ارز (ISO 4217): IRR، USD، EUR ...
    /// توجه: مبالغ ایران را به «ریال» (IRR) ذخیره کنید و تومان را فقط در نمایش تبدیل کنید.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<CurrencyCode>))]
    public readonly record struct CurrencyCode : IStringValueObject<CurrencyCode>
    {
        public static readonly CurrencyCode IRR = new("IRR");
        public static readonly CurrencyCode USD = new("USD");
        public static readonly CurrencyCode EUR = new("EUR");
        public static readonly CurrencyCode AED = new("AED");

        public string Value { get; }

        public CurrencyCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(CurrencyCode));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(CurrencyCode));
        }

        public bool IsEmpty => Value is null;

        public static CurrencyCode Parse(string value) => new(value);

        public static bool TryParse(string? value, out CurrencyCode result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new CurrencyCode(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = input?.Trim().ToUpperInvariant();
            return v is { Length: 3 } && v.All(char.IsAsciiLetterUpper) ? v : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }

}
