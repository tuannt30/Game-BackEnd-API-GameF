using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameApi.DTOs;

public sealed class RejectTopupRequest
{
    [JsonPropertyName("note")]
    public string Note { get; set; } = string.Empty;
}
