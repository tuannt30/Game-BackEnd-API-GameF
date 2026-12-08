using System.Text.Json;
using System.Text.Json.Serialization;
using GameApi.Models;

namespace GameApi.DTOs;

public sealed class MeResponseConverter : JsonConverter<MeResponse>
{
    public override MeResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => throw new NotImplementedException();

    public override void Write(Utf8JsonWriter writer, MeResponse value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("id", value.Id);
        writer.WriteString("username", value.Username);
        writer.WriteString("role", value.Role);
        writer.WriteString("accountCode", value.AccountCode);
        writer.WriteNumber("balance", value.Balance);
        writer.WriteString("createdAt", value.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ"));
        writer.WriteEndObject();
    }
}
