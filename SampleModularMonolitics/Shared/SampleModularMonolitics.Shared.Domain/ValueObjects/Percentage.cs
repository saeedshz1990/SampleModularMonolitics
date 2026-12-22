using SampleModularMonolitics.Shared.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>درصد بین ۰ تا ۱۰۰ (مثلاً نرخ مالیات یا بیمه). مقدار پیش‌فرض یعنی ۰٪ و معتبر است.</summary>
    [JsonConverter(typeof(PercentageJsonConverter))]
    public readonly record struct Percentage
    {
        public decimal Value { get; }

        public Percentage(decimal value)
        {
            if (value is < 0m or > 100m)
                throw new InvalidValueObjectStateException("ValidationErrorOutOfRange", nameof(Percentage));

            Value = value;
        }

        public static Percentage Zero => default;

        /// <summary>درصدِ این مقدار (بدون گرد کردن): ۱۰٪ از ۲۰۰۰ = ۲۰۰.</summary>
        public decimal Of(decimal amount) => amount * Value / 100m;

        /// <summary>به‌صورت کسر: ۱۰٪ = ۰٫۱.</summary>
        public decimal AsFraction => Value / 100m;

        public override string ToString() => $"{Value}%";
    }

    public sealed class PercentageJsonConverter : JsonConverter<Percentage>
    {
        public override Percentage Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.Number || !reader.TryGetDecimal(out var value))
                throw new JsonException("Invalid Percentage value.");

            try
            {
                return new Percentage(value);
            }
            catch (DomainStateException)
            {
                throw new JsonException("Invalid Percentage value.");
            }
        }

        public override void Write(Utf8JsonWriter writer, Percentage value, JsonSerializerOptions options)
            => writer.WriteNumberValue(value.Value);
    }
}
