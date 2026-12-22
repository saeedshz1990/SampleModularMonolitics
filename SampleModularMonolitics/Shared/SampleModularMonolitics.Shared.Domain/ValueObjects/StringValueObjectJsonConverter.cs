using SampleModularMonolitics.Shared.Domain.Common;
using SampleModularMonolitics.Shared.Domain.Exceptions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// ساختارها در System.Text.Json از سازنده اعتبارسنج رد می‌شوند و مقدار پیش‌فرض (خالی) می‌گیرند؛
    /// این Converter مقدار را با Parse (یعنی با اعتبارسنجی) می‌خواند و خطا را به JsonException تبدیل می‌کند.
    /// </summary>
    public sealed class StringValueObjectJsonConverter<T> : JsonConverter<T> where T : struct, IStringValueObject<T>
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException($"Invalid {typeof(T).Name} value.");

            try
            {
                return T.Parse(reader.GetString()!);
            }
            catch (DomainStateException)
            {
                throw new JsonException($"Invalid {typeof(T).Name} value.");
            }
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.Value);
    }
}
