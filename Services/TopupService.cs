using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public sealed class TopupService(AppDbContext db)
{
    public async Task<IReadOnlyList<TopupPackageResponse>> GetPackagesAsync() =>
        await db.TopupPackages
            .Where(p => p.IsActive)
            .OrderBy(p => p.Price)
            .Select(p => new TopupPackageResponse(p.Id, p.Name, p.Price, p.Xu, p.BonusXu, p.Xu + p.BonusXu))
            .ToListAsync();

    public async Task<IReadOnlyList<TopupOrderResponse>> GetMyOrdersAsync(int accountId) =>
        await db.TopupOrders
            .Include(o => o.Package)
            .Where(o => o.AccountId == accountId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new TopupOrderResponse(
                o.Id, o.AccountId, o.PackageId, o.Package!.Name, o.Amount, o.XuReceived,
                o.TransferContent, o.Status, o.Note, o.CreatedAt, o.ProcessedAt, o.ProcessedById))
            .ToListAsync();

    public async Task<(bool Success, string? ErrorMessage)> CreateOrderAsync(int accountId, int packageId)
    {
        var package = await db.TopupPackages.FindAsync(packageId);
        if (package is null || !package.IsActive)
            return (false, "Gói nạp không tồn tại hoặc đã ngừng bán");

        var hasPending = await db.TopupOrders.AnyAsync(o => o.AccountId == accountId && o.Status == TopupStatus.Pending);
        if (hasPending)
            return (false, "Bạn đang có đơn nạp chờ duyệt. Hãy chờ admin xử lý hoặc hủy đơn đó.");

        var account = await db.Accounts.FindAsync(accountId);
        if (account is null)
            return (false, "Tài khoản không tồn tại");

        var order = new TopupOrder
        {
            AccountId = accountId,
            PackageId = packageId,
            Amount = package.Price,
            XuReceived = package.Xu + package.BonusXu,
            TransferContent = account.AccountCode,
            Status = TopupStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        db.TopupOrders.Add(order);
        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> CancelOrderAsync(int accountId, int orderId)
    {
        var order = await db.TopupOrders.FindAsync(orderId);
        if (order is null || order.AccountId != accountId)
            return (false, "Không tìm thấy đơn nạp của bạn");

        if (order.Status != TopupStatus.Pending)
            return (false, "Đơn này đã được xử lý, không hủy được");

        order.Status = TopupStatus.Cancelled;
        order.ProcessedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (true, null);
    }
}