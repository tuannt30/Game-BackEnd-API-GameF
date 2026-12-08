using System.Text.Json.Serialization;

namespace GameApi.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TopupStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}