using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameApi.DTOs;

public sealed record CreateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)]
    [property: JsonPropertyName("name")]
    string Name,

    [Required]
    [property: JsonPropertyName("classId")]
    int ClassId);

public sealed record UpdateCharacterRequest(
    [Required, StringLength(50, MinimumLength = 2)]
    [property: JsonPropertyName("name")]
    string Name);

public sealed record CharacterResponse(
    int Id,
    string Name,
    int ClassId,
    string ClassName,
    int Level,
    int Hp,
    int Attack,
    int Defense,
    int AccountId);

public sealed record CharacterClassResponse(
    int Id,
    string Name,
    int BaseHp,
    int BaseAttack,
    int BaseDefense,
    int HpPerLevel,
    int AttackPerLevel,
    int DefensePerLevel);

public sealed record LevelUpResponse(
    int Id,
    string Name,
    int ClassId,
    string ClassName,
    int Level,
    int Hp,
    int Attack,
    int Defense,
    int AccountId);