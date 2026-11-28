using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameApi.DTOs;

public sealed record CreateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)]
    [property: JsonPropertyName("name")]
    string Name,

    [Required, StringLength(30, MinimumLength = 1)]
    [property: JsonPropertyName("class")]
    string Class);

public sealed record UpdateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)]
    [property: JsonPropertyName("name")]
    string Name,

    [Required, StringLength(30, MinimumLength = 1)]
    [property: JsonPropertyName("class")]
    string Class,

    [Required, Range(1, 100)]
    [property: JsonPropertyName("level")]
    int? Level,

    [Required, Range(0, 100000)]
    [property: JsonPropertyName("hp")]
    int? Hp);

public sealed record CharacterResponse(int Id, string Name, string Class, int Level, int Hp, int AccountId);
