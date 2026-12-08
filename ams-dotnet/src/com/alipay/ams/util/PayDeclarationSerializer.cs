using System.IO;
using System.Text;
using System.Text.Json;

namespace com.alipay.ams.util
{
    internal static class PayDeclarationSerializer
    {
        internal static string Apply(string path, string body)
        {
            if (path != "/ams/api/v1/payments/pay" && path != "/ams/sandbox/api/v1/payments/pay"
                && path != "/v1/payments/pay") return body;
            using var document = JsonDocument.Parse(body);
            if (!document.RootElement.TryGetProperty("order", out var order)
                || order.ValueKind != JsonValueKind.Object
                || !order.TryGetProperty("needDeclaration", out var preference)
                || (preference.ValueKind != JsonValueKind.True && preference.ValueKind != JsonValueKind.False))
                return body;
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                writer.WriteStartObject();
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    if (property.Name != "order") { property.WriteTo(writer); continue; }
                    writer.WritePropertyName(property.Name);
                    writer.WriteStartObject();
                    foreach (var member in order.EnumerateObject())
                    {
                        if (member.Name == "needDeclaration")
                            writer.WriteString(member.Name, preference.GetBoolean() ? "true" : "false");
                        else member.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndObject();
            }
            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}
