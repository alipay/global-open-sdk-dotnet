using System.IO;
using System.Text;
using System.Text.Json;

namespace com.alipay.ams.util
{
    // Scoped to AlipayPayRequest; the SDK-wide serialization options are unchanged.
    internal static class InlineSubscriptionPaySerialization
    {
        internal static string Normalize(string body, bool inlineSubscription)
        {
            using (var document = JsonDocument.Parse(body))
            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    writer.WriteStartObject();
                    foreach (var property in document.RootElement.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.Null &&
                            (property.NameEquals("subscription") ||
                             (inlineSubscription && (property.NameEquals("order") ||
                                                     property.NameEquals("paymentAmount")))))
                        {
                            continue;
                        }
                        property.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }
}
