using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// شماره موبایل ایران. ورودی‌های 09123456789، +989123456789، 00989123456789، 9123456789
    /// و ارقام فارسی همه به شکل استاندارد 09123456789 تبدیل می‌شوند.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<MobileNumber>))]
    public readonly record struct MobileNumber : IStringValueObject<MobileNumber>
    {
        public string Value { get; }

        public MobileNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(MobileNumber));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(MobileNumber));
        }

        public bool IsEmpty => Value is null;

        /// <summary>قالب بین‌المللی: +989123456789</summary>
        public string ToE164() => "+98" + Value[1..];

        public static MobileNumber Parse(string value) => new(value);

        public static bool TryParse(string? value, out MobileNumber result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new MobileNumber(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var text = PersianTextNormalizer.NormalizeDigits(input).Trim();
            var sb = new StringBuilder();
            foreach (var c in text)
            {
                if (char.IsAsciiDigit(c))
                    sb.Append(c);
                else if (c == '+' && sb.Length == 0)
                    sb.Append(c);
                else if (c is ' ' or '-' or '(' or ')')
                    continue;
                else
                    return null;
            }

            var s = sb.ToString();
            if (s.StartsWith("+98", StringComparison.Ordinal)) s = "0" + s[3..];
            else if (s.StartsWith("0098", StringComparison.Ordinal)) s = "0" + s[4..];
            else if (s.StartsWith("98", StringComparison.Ordinal) && s.Length == 12) s = "0" + s[2..];
            else if (s.Length == 10 && s[0] == '9') s = "0" + s;

            return s.Length == 11 && s.StartsWith("09", StringComparison.Ordinal) && s.All(char.IsAsciiDigit) ? s : null;
        }

        public override string ToString() => Value ?? string.Empty;
    }

}
