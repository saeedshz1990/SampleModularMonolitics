using System.Text.Json;
using System.Text.Json.Serialization;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>BusinessId را در JSON به‌صورت رشته ساده (Guid) می‌نویسد و می‌خواند.</summary>
    public sealed class BusinessIdJsonConverter : JsonConverter<BusinessId>
    {
        public override BusinessId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String || !BusinessId.TryParse(reader.GetString(), out var id))
                throw new JsonException("Invalid BusinessId value.");

            return id;
        }

        public override void Write(Utf8JsonWriter writer, BusinessId value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.Value);
    }
}
