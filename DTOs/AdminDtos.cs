using System.Text.Json.Serialization;
using GameApi.Models;

namespace GameApi.DTOs;

public sealed record AdminAccountResponse(
    int Id,
    string Username,
    string Role,
    string AccountCode,
    int Balance,
    int CharacterCount,
    DateTime CreatedAt);

public sealed record AdminCharacterResponse(
    int Id,
    string Name,
    int ClassId,
    string ClassName,
    int Level,
    int Hp,
    int Attack,
    int Defense,
    int AccountId,
    string OwnerUsername);