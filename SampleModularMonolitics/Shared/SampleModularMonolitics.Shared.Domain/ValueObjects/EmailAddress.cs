using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// نشانی ایمیل (با حروف کوچک ذخیره می‌شود). فقط شکل ظاهری بررسی می‌شود؛
    /// وجود واقعی ایمیل را فقط ایمیل تأیید ثابت می‌کند.
    /// </summary>
    [JsonConverter(typeof(StringValueObjectJsonConverter<EmailAddress>))]
    public readonly record struct EmailAddress : IStringValueObject<EmailAddress>
    {
        public string Value { get; }

        public EmailAddress(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(EmailAddress));

            Value = Normalize(value) ?? throw new InvalidValueObjectStateException("ValidationErrorInvalidValue", nameof(EmailAddress));
        }

        public bool IsEmpty => Value is null;

        public static EmailAddress Parse(string value) => new(value);

        public static bool TryParse(string? value, out EmailAddress result)
        {
            var normalized = Normalize(value);
            if (normalized is null)
            {
                result = default;
                return false;
            }

            result = new EmailAddress(normalized);
            return true;
        }

        private static string? Normalize(string? input)
        {
            var v = input?.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(v) || v.Length > 254 || v.Any(char.IsWhiteSpace))
                return null;

            var at = v.IndexOf('@');
            if (at <= 0 || at > 64 || at != v.LastIndexOf('@') || at == v.Length - 1)
                return null;

            var domain = v[(at + 1)..];
            if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.') || domain.Contains(".."))
                return null;

            return v;
        }

        public override string ToString() => Value ?? string.Empty;
    }
}
