using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/characters")]
public sealed class CharactersController(CharacterService characterService, ILogger<CharactersController> logger) : ControllerBase
{
    private int? GetCurrentAccountId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                 ?? User.FindFirstValue("sub")
                 ?? User.FindFirstValue("id");

        if (int.TryParse(idStr, out var id))
            return id;
        return null;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CharacterResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMine()
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        return Ok(await characterService.GetMine(accountId.Value));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var character = await characterService.GetByIdAsync(accountId.Value, id);
        return character is null ? NotFound(new { message = "Không tìm thấy nhân vật." }) : Ok(character);
    }

    [HttpPost]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateCharacterRequest request)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (request is null)
            return BadRequest(new { message = "Dữ liệu yêu cầu không hợp lệ." });

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 2 || request.Name.Trim().Length > 50)
            return BadRequest(new { message = "Tên nhân vật phải từ 2 đến 50 ký tự." });

        if (request.Class != "Warrior" && request.Class != "Mage" && request.Class != "Archer")
            return BadRequest(new { message = "Lớp nhân vật không hợp lệ. Chỉ chấp nhận: Warrior, Mage, Archer." });

        try
        {
            var character = await characterService.CreateAsync(accountId.Value, request);
            if (character is null)
                return Unauthorized(new { message = "Tài khoản không tồn tại hoặc phiên đăng nhập hết hạn." });

            return StatusCode(StatusCodes.Status201Created, character);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            logger.LogError(ex, "Database update error while creating character for account {AccountId}", accountId);
            return BadRequest(new { message = "Lỗi cơ sở dữ liệu khi tạo nhân vật. Vui lòng kiểm tra lại thông tin." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while creating character for account {AccountId}", accountId);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Lỗi máy chủ nội bộ: {ex.Message}" });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateCharacterRequest request)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (request is null)
            return BadRequest(new { message = "Dữ liệu yêu cầu không hợp lệ." });

        var character = await characterService.UpdateAsync(accountId.Value, id, request);
        return character is null
            ? NotFound(new { message = "Không tìm thấy nhân vật của bạn" })
            : Ok(character);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var success = await characterService.Delete(accountId.Value, id);
        if (!success)
            return NotFound(new { message = "Không tìm thấy nhân vật của bạn" });

        return NoContent();
    }
}
