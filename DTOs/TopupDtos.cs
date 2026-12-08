using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using GameApi.Models;

namespace GameApi.DTOs;

public sealed record TopupPackageResponse(
    int Id,
    string Name,
    int Price,
    int Xu,
    int BonusXu,
    int TotalXu);

public sealed class CreateTopupRequest
{
    [Required]
    [property: JsonPropertyName("packageId")]
    public int PackageId { get; set; }
}

[JsonConverter(typeof(TopupOrderResponseConverter))]
public sealed record TopupOrderResponse(
    int Id,
    int AccountId,
    int PackageId,
    string PackageName,
    int Amount,
    int XuReceived,
    string TransferContent,
    TopupStatus Status,
    string? Note,
    DateTime CreatedAt,
    DateTime? ProcessedAt,
    int? ProcessedById);

public sealed class AdminTopupOrderResponse
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public int PackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public int Amount { get; set; }
    public int XuReceived { get; set; }
    public string TransferContent { get; set; } = string.Empty;
    public TopupStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public int? ProcessedById { get; set; }
}
