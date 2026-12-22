using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>کد پستی ۱۰ رقمی (فقط فرمت بررسی می‌شود).</summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<PostalCode>))]
    public readonly record struct PostalCode : IStringValueObject<PostalCode>
    {
        public string Value { get; }

        public PostalCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(PostalCode));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(PostalCode));
        }

        public bool IsEmpty => Value is null;

        public static PostalCode Parse(string value) => new(value);

        public static bool TryParse(string? value, out PostalCode result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new PostalCode(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = PersianTextNormalizer.NormalizeDigits(input).Replace("-", "").Replace(" ", "").Trim();
            return v.Length == 10 && v.All(char.IsAsciiDigit) ? v : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
