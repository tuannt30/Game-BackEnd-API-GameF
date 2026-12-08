using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/characters")]
[Authorize]
public sealed class CharactersController(CharacterService characterService) : ControllerBase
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
        return character is null ? NotFound(new { message = "Không tìm thấy nhân vật của bạn" }) : Ok(character);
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

        var character = await characterService.CreateAsync(accountId.Value, request);
        if (character is null)
            return BadRequest(new { message = "Lớp nhân vật không tồn tại" });

        return StatusCode(StatusCodes.Status201Created, character);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateCharacterRequest request)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        if (request is null || string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 2 || request.Name.Trim().Length > 50)
            return BadRequest(new { message = "Tên nhân vật phải từ 2 đến 50 ký tự." });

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

    [HttpPost("{id:int}/level-up")]
    [ProducesResponseType<CharacterResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> LevelUp(int id)
    {
        var accountId = GetCurrentAccountId();
        if (accountId is null)
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });

        var (response, error) = await characterService.LevelUpAsync(accountId.Value, id);
        if (error == "NotFound")
            return NotFound(new { message = "Không tìm thấy nhân vật của bạn" });

        if (error == "MaxLevel")
            return Conflict(new { message = "Nhân vật đã đạt cấp tối đa (100)" });

        return Ok(response);
    }
}