using System.Text.Json;
using System.Text.Json.Serialization;
using GameApi.Models;

namespace GameApi.DTOs;

public sealed class TopupOrderResponseConverter : JsonConverter<TopupOrderResponse>
{
    public override TopupOrderResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, TopupOrderResponse value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("id", value.Id);
        writer.WriteNumber("accountId", value.AccountId);
        writer.WriteNumber("packageId", value.PackageId);
        writer.WriteString("packageName", value.PackageName);
        writer.WriteNumber("amount", value.Amount);
        writer.WriteNumber("xuReceived", value.XuReceived);
        writer.WriteString("transferContent", value.TransferContent);
        writer.WriteString("status", value.Status.ToString());
        if (value.Note is not null)
            writer.WriteString("note", value.Note);
        else
            writer.WriteNull("note");
        writer.WriteString("createdAt", value.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ"));
        if (value.ProcessedAt.HasValue)
            writer.WriteString("processedAt", value.ProcessedAt.Value.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ"));
        else
            writer.WriteNull("processedAt");
        if (value.ProcessedById.HasValue)
            writer.WriteNumber("processedById", value.ProcessedById.Value);
        else
            writer.WriteNull("processedById");
        writer.WriteEndObject();
    }
}
