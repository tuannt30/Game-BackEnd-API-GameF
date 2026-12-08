using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize]
public sealed class AccountsController(AuthService authService) : ControllerBase
{
    private int? GetCurrentAccountId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                 ?? User.FindFirstValue("sub")
                 ?? User.FindFirstValue("id");

        return int.TryParse(idStr, out var id) ? id : null;
    }

    [HttpGet("me")]
    [ProducesResponseType<MeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe()
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var me = await authService.GetMeAsync(accountId.Value);
        return me is null
            ? Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." })
            : Ok(me);
    }

    [HttpPut("me/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (request is null || string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 6 || request.NewPassword.Length > 100)
            return BadRequest(new { message = "Mật khẩu mới phải từ 6 đến 100 ký tự" });

        var success = await authService.ChangePasswordAsync(accountId.Value, request.CurrentPassword, request.NewPassword);
        if (!success)
            return BadRequest(new { message = "Mật khẩu hiện tại không đúng" });

        return NoContent();
    }
}