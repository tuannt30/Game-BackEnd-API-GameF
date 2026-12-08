using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public sealed class AdminService(AppDbContext db)
{
    public async Task<IReadOnlyList<AdminTopupOrderResponse>> GetTopupOrdersAsync(TopupStatus? status)
    {
        var query = db.TopupOrders
            .Include(o => o.Account)
            .Include(o => o.Package)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        List<TopupOrder> orders;
        if (status == TopupStatus.Pending)
        {
            orders = await query.OrderBy(o => o.CreatedAt).ToListAsync();
        }
        else
        {
            orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
        }

        return orders.Select(o => new AdminTopupOrderResponse
        {
            Id = o.Id,
            AccountId = o.AccountId,
            Username = o.Account?.Username ?? string.Empty,
            AccountCode = o.Account?.AccountCode ?? string.Empty,
            PackageId = o.PackageId,
            PackageName = o.Package?.Name ?? string.Empty,
            Amount = o.Amount,
            XuReceived = o.XuReceived,
            TransferContent = o.TransferContent,
            Status = o.Status,
            Note = o.Note,
            CreatedAt = o.CreatedAt,
            ProcessedAt = o.ProcessedAt,
            ProcessedById = o.ProcessedById
        }).ToList();
    }

    public async Task<(bool Success, string? ErrorMessage)> ApproveTopupAsync(int orderId, int adminId)
    {
        using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var order = await db.TopupOrders.FindAsync(orderId);
            if (order is null)
                return (false, "Không tìm thấy đơn nạp");

            if (order.Status != TopupStatus.Pending)
                return (false, "Đơn đã được xử lý trước đó");

            var updatedRows = await db.TopupOrders
                .Where(o => o.Id == orderId && o.Status == TopupStatus.Pending)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, TopupStatus.Approved)
                    .SetProperty(o => o.ProcessedAt, DateTime.UtcNow)
                    .SetProperty(o => o.ProcessedById, adminId));

            if (updatedRows == 0)
                return (false, "Đơn đã được xử lý trước đó");

            await db.Accounts
                .Where(a => a.Id == order.AccountId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.Balance, a => a.Balance + order.XuReceived));

            await transaction.CommitAsync();
            return (true, null);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> RejectTopupAsync(int orderId, string note, int adminId)
    {
        var order = await db.TopupOrders.FindAsync(orderId);
        if (order is null)
            return (false, "Không tìm thấy đơn nạp");

        if (order.Status != TopupStatus.Pending)
            return (false, "Đơn đã được xử lý trước đó");

        var updatedRows = await db.TopupOrders
            .Where(o => o.Id == orderId && o.Status == TopupStatus.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.Status, TopupStatus.Rejected)
                .SetProperty(o => o.Note, note)
                .SetProperty(o => o.ProcessedAt, DateTime.UtcNow)
                .SetProperty(o => o.ProcessedById, adminId));

        if (updatedRows == 0)
            return (false, "Đơn đã được xử lý trước đó");

        return (true, null);
    }

    public async Task<IReadOnlyList<AdminAccountResponse>> GetAccountsAsync() =>
        await db.Accounts
            .Include(a => a.Role)
            .Include(a => a.Characters)
            .OrderBy(a => a.Id)
            .Select(a => new AdminAccountResponse(
                a.Id,
                a.Username,
                a.Role != null ? a.Role.Name : "Player",
                a.AccountCode,
                a.Balance,
                a.Characters.Count,
                a.CreatedAt))
            .ToListAsync();

    public async Task<IReadOnlyList<AdminCharacterResponse>> GetCharactersAsync() =>
        await db.Characters
            .Include(c => c.CharacterClass)
            .Include(c => c.Account)
            .OrderBy(c => c.Id)
            .Select(c => new AdminCharacterResponse(
                c.Id,
                c.Name,
                c.ClassId,
                c.CharacterClass!.Name,
                c.Level,
                c.Hp,
                c.Attack,
                c.Defense,
                c.AccountId,
                c.Account!.Username))
            .ToListAsync();

    public async Task<bool> DeleteCharacterAsync(int characterId)
    {
        var character = await db.Characters.FindAsync(characterId);
        if (character is null)
            return false;

        db.Characters.Remove(character);
        await db.SaveChangesAsync();
        return true;
    }
}