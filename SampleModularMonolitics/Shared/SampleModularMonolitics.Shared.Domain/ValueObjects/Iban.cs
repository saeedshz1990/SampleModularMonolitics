using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// شماره شبا (IR + ۲۴ رقم) با بررسی رقم کنترل (mod 97). اگر «IR» نوشته نشده باشد، اضافه می‌شود.
    /// فاصله و خط تیره و ارقام فارسی نرمال می‌شوند.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<Iban>))]
    public readonly record struct Iban : IStringValueObject<Iban>
    {
        public string Value { get; }

        public Iban(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(Iban));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(Iban));
        }

        public bool IsEmpty => Value is null;

        /// <summary>نمایش گروه‌های چهارتایی: IR06 2960 0000 ...</summary>
        public string ToDisplayString()
        {
            var value = Value;
            if (value is null)
                return string.Empty;

            return string.Join(' ', Enumerable.Range(0, (value.Length + 3) / 4)
                .Select(i => value.Substring(i * 4, Math.Min(4, value.Length - (i * 4)))));
        }

        public static Iban Parse(string value) => new(value);

        public static bool TryParse(string? value, out Iban result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new Iban(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = PersianTextNormalizer.NormalizeDigits(input).Replace(" ", "").Replace("-", "").Trim().ToUpperInvariant();

            if (v.Length == 24 && v.All(char.IsAsciiDigit))
                v = "IR" + v;

            if (v.Length != 26 || !v.StartsWith("IR", StringComparison.Ordinal) || !v.Skip(2).All(char.IsAsciiDigit))
                return null;

            return Mod97(v) == 1 ? v : null;
        }

        private static int Mod97(string iban)
        {
            var rearranged = string.Concat(iban.AsSpan(4), iban.AsSpan(0, 4));
            var remainder = 0;
            foreach (var ch in rearranged)
            {
                if (char.IsAsciiDigit(ch))
                    remainder = ((remainder * 10) + (ch - '0')) % 97;
                else
                    remainder = ((remainder * 100) + (ch - 'A' + 10)) % 97;
            }

            return remainder;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
