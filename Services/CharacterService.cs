using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public sealed class CharacterService(AppDbContext db)
{
    public async Task<IReadOnlyList<CharacterClassResponse>> GetClassesAsync() =>
        await db.CharacterClasses
            .OrderBy(c => c.Id)
            .Select(c => new CharacterClassResponse(
                c.Id, c.Name, c.BaseHp, c.BaseAttack, c.BaseDefense, c.HpPerLevel, c.AttackPerLevel, c.DefensePerLevel))
            .ToListAsync();

    public async Task<CharacterResponse?> CreateAsync(int accountId, CreateCharacterRequest request)
    {
        var charClass = await db.CharacterClasses.FindAsync(request.ClassId);
        if (charClass is null)
            return null;

        var accountExists = await db.Accounts.AnyAsync(a => a.Id == accountId);
        if (!accountExists)
            return null;

        int level = 1;
        var character = new Character
        {
            Name = request.Name.Trim(),
            ClassId = request.ClassId,
            Level = level,
            Hp = charClass.BaseHp + (level - 1) * charClass.HpPerLevel,
            Attack = charClass.BaseAttack + (level - 1) * charClass.AttackPerLevel,
            Defense = charClass.BaseDefense + (level - 1) * charClass.DefensePerLevel,
            AccountId = accountId,
            CreatedAt = DateTime.UtcNow
        };

        db.Characters.Add(character);
        await db.SaveChangesAsync();

        return new CharacterResponse(
            character.Id, character.Name, character.ClassId, charClass.Name,
            character.Level, character.Hp, character.Attack, character.Defense, character.AccountId);
    }

    public async Task<IReadOnlyList<CharacterResponse>> GetMine(int accountId) =>
        await db.Characters
            .Include(c => c.CharacterClass)
            .Where(character => character.AccountId == accountId)
            .OrderBy(character => character.Id)
            .Select(c => new CharacterResponse(
                c.Id, c.Name, c.ClassId, c.CharacterClass!.Name,
                c.Level, c.Hp, c.Attack, c.Defense, c.AccountId))
            .ToListAsync();

    public async Task<CharacterResponse?> GetByIdAsync(int accountId, int characterId)
    {
        var c = await db.Characters
            .Include(ch => ch.CharacterClass)
            .SingleOrDefaultAsync(item => item.Id == characterId && item.AccountId == accountId);

        return c is null ? null : new CharacterResponse(
            c.Id, c.Name, c.ClassId, c.CharacterClass!.Name,
            c.Level, c.Hp, c.Attack, c.Defense, c.AccountId);
    }

    public async Task<CharacterResponse?> UpdateAsync(int accountId, int characterId, UpdateCharacterRequest request)
    {
        var c = await db.Characters
            .Include(ch => ch.CharacterClass)
            .SingleOrDefaultAsync(item => item.Id == characterId && item.AccountId == accountId);
        if (c is null)
            return null;

        c.Name = request.Name;
        await db.SaveChangesAsync();

        return new CharacterResponse(
            c.Id, c.Name, c.ClassId, c.CharacterClass!.Name,
            c.Level, c.Hp, c.Attack, c.Defense, c.AccountId);
    }

    public async Task<bool> Delete(int accountId, int id)
    {
        var character = await db.Characters.FindAsync(id);
        if (character is null || character.AccountId != accountId)
            return false;

        db.Characters.Remove(character);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<(CharacterResponse? Response, string? ErrorReason)> LevelUpAsync(int accountId, int characterId)
    {
        var c = await db.Characters
            .Include(ch => ch.CharacterClass)
            .SingleOrDefaultAsync(item => item.Id == characterId && item.AccountId == accountId);

        if (c is null)
            return (null, "NotFound");

        if (c.Level >= 100)
            return (null, "MaxLevel");

        c.Level += 1;
        var charClass = c.CharacterClass!;
        c.Hp = charClass.BaseHp + (c.Level - 1) * charClass.HpPerLevel;
        c.Attack = charClass.BaseAttack + (c.Level - 1) * charClass.AttackPerLevel;
        c.Defense = charClass.BaseDefense + (c.Level - 1) * charClass.DefensePerLevel;

        await db.SaveChangesAsync();

        return (new CharacterResponse(
            c.Id, c.Name, c.ClassId, charClass.Name,
            c.Level, c.Hp, c.Attack, c.Defense, c.AccountId), null);
    }
}