using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;

namespace GameApi.Services;

public sealed class AuthService(AppDbContext db, IConfiguration configuration)
{
    private readonly PasswordHasher<Account> passwordHasher = new();
    private static readonly string AccountCodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<AccountResponse?> RegisterAsync(RegisterRequest request)
    {
        if (await db.Accounts.AnyAsync(account => account.Username == request.Username))
            return null;

        var accountCode = GenerateUniqueAccountCode();
        var account = new Account
        {
            Username = request.Username,
            PasswordHash = string.Empty,
            AccountCode = accountCode,
            Balance = 0,
            RoleId = 2
        };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        return new AccountResponse(account.Id, account.Username, "Player", account.AccountCode, account.Balance, account.CreatedAt);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var account = await db.Accounts
            .Include(a => a.Role)
            .SingleOrDefaultAsync(item => item.Username == request.Username);
        if (account is null || passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return null;

        var keyText = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT signing key is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var roleName = account.Role?.Name ?? "Player";
        var token = new JwtSecurityToken(
            claims: [
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, roleName)
            ],
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: credentials);

        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), account.Username, roleName);
    }

    public async Task<MeResponse?> GetMeAsync(int accountId)
    {
        var account = await db.Accounts
            .Include(a => a.Role)
            .SingleOrDefaultAsync(a => a.Id == accountId);
        if (account is null)
            return null;

        return new MeResponse(account.Id, account.Username, account.Role?.Name ?? "Player", account.AccountCode, account.Balance, account.CreatedAt);
    }

    public async Task<bool> ChangePasswordAsync(int accountId, string currentPassword, string newPassword)
    {
        var account = await db.Accounts.SingleOrDefaultAsync(a => a.Id == accountId);
        if (account is null)
            return false;

        var result = passwordHasher.VerifyHashedPassword(account, account.PasswordHash, currentPassword);
        if (result == PasswordVerificationResult.Failed)
            return false;

        account.PasswordHash = passwordHasher.HashPassword(account, newPassword);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task EnsureAdminAsync()
    {
        var hasAdmin = await db.Accounts.AnyAsync(a => a.RoleId == 1);
        if (!hasAdmin)
        {
            var adminUsername = configuration["SeedAdmin:Username"] ?? "admin";
            var adminPassword = configuration["SeedAdmin:Password"] ?? "Admin@123";
            var existingAdmin = await db.Accounts.SingleOrDefaultAsync(a => a.Username == adminUsername);
            if (existingAdmin is null)
            {
                var admin = new Account
                {
                    Username = adminUsername,
                    PasswordHash = string.Empty,
                    AccountCode = GenerateUniqueAccountCode(),
                    Balance = 0,
                    RoleId = 1
                };
                admin.PasswordHash = passwordHasher.HashPassword(admin, adminPassword);
                db.Accounts.Add(admin);
                await db.SaveChangesAsync();
            }
            else if (existingAdmin.RoleId != 1)
            {
                existingAdmin.RoleId = 1;
                await db.SaveChangesAsync();
            }
        }
    }

    private string GenerateUniqueAccountCode()
    {
        var rng = RandomNumberGenerator.Create();
        var buffer = new byte[6];
        string code;
        do
        {
            rng.GetBytes(buffer);
            var chars = new char[6];
            for (int i = 0; i < 6; i++)
            {
                chars[i] = AccountCodeChars[buffer[i] % AccountCodeChars.Length];
            }
            code = "GA" + new string(chars);
        } while (db.Accounts.Any(a => a.AccountCode == code));
        return code;
    }
}