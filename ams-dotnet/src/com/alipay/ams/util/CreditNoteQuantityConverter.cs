using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace com.alipay.ams.util
{
    /// <summary>Binds legacy quantity strings to native JSON integers.</summary>
    public class CreditNoteQuantityConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
            {
                if (!reader.TryGetInt32(out int value))
                    throw new JsonException("Quantity must be an integer.");
                return value.ToString(CultureInfo.InvariantCulture);
            }
            if (reader.TokenType == JsonTokenType.Null)
                return null;
            if (reader.TokenType == JsonTokenType.String)
            {
                string value = reader.GetString();
                if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _))
                    throw new JsonException("Quantity must be an integer string.");
                return value;
            }
            throw new JsonException("Quantity must be an integer or an integer string.");
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int quantity))
                throw new JsonException("Quantity must be an integer string.");
            writer.WriteNumberValue(quantity);
        }
    }
}
