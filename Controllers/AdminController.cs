using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using GameApi.DTOs;
using GameApi.Models;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController(AdminService adminService) : ControllerBase
{
    private int? GetCurrentAccountId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                 ?? User.FindFirstValue("sub")
                 ?? User.FindFirstValue("id");

        return int.TryParse(idStr, out var id) ? id : null;
    }

    [HttpGet("topups")]
    [ProducesResponseType<IReadOnlyList<AdminTopupOrderResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopupOrders([FromQuery] TopupStatus? status)
    {
        return Ok(await adminService.GetTopupOrdersAsync(status));
    }

    [HttpPut("topups/{id:int}/approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApproveTopup(int id)
    {
        var adminId = GetCurrentAccountId();
        if (adminId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var (success, error) = await adminService.ApproveTopupAsync(id, adminId.Value);
        if (!success)
        {
            if (error == "Không tìm thấy đơn nạp")
                return NotFound(new { message = error });
            return Conflict(new { message = error });
        }

        return Ok(new { message = "Duyệt đơn nạp thành công" });
    }

    [HttpPut("topups/{id:int}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RejectTopup(int id, [FromBody] RejectTopupRequest request)
    {
        var adminId = GetCurrentAccountId();
        if (adminId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (string.IsNullOrWhiteSpace(request.Note) || request.Note.Trim().Length < 3 || request.Note.Trim().Length > 255)
            return BadRequest(new { message = "Lý do từ chối phải từ 3 đến 255 ký tự" });

        var (success, error) = await adminService.RejectTopupAsync(id, request.Note.Trim(), adminId.Value);
        if (!success)
        {
            if (error == "Không tìm thấy đơn nạp")
                return NotFound(new { message = error });
            return Conflict(new { message = error });
        }

        return Ok(new { message = "Từ chối đơn nạp thành công" });
    }

    [HttpGet("accounts")]
    [ProducesResponseType<IReadOnlyList<AdminAccountResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccounts()
    {
        return Ok(await adminService.GetAccountsAsync());
    }

    [HttpGet("characters")]
    [ProducesResponseType<IReadOnlyList<AdminCharacterResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCharacters()
    {
        return Ok(await adminService.GetCharactersAsync());
    }

    [HttpDelete("characters/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCharacter(int id)
    {
        var success = await adminService.DeleteCharacterAsync(id);
        if (!success)
            return NotFound(new { message = "Không tìm thấy nhân vật" });

        return NoContent();
    }
}