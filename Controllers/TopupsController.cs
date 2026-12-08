using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/topups")]
[Authorize]
public sealed class TopupsController(TopupService topupService) : ControllerBase
{
    private int? GetCurrentAccountId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                 ?? User.FindFirstValue("sub")
                 ?? User.FindFirstValue("id");

        return int.TryParse(idStr, out var id) ? id : null;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TopupOrderResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyOrders()
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        return Ok(await topupService.GetMyOrdersAsync(accountId.Value));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateOrder(CreateTopupRequest request)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (request is null || request.PackageId <= 0)
            return BadRequest(new { message = "Gói nạp không tồn tại hoặc đã ngừng bán" });

        var (success, error) = await topupService.CreateOrderAsync(accountId.Value, request.PackageId);
        if (!success)
        {
            if (error!.Contains("đang có đơn nạp chờ duyệt"))
                return Conflict(new { message = error });
            return BadRequest(new { message = error });
        }

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var (success, error) = await topupService.CancelOrderAsync(accountId.Value, id);
        if (!success)
        {
            if (error == "Không tìm thấy đơn nạp của bạn")
                return NotFound(new { message = error });
            return Conflict(new { message = error });
        }

        return Ok(new { message = "Hủy đơn nạp thành công" });
    }
}