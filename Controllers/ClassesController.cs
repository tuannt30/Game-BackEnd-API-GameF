using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/classes")]
public sealed class ClassesController(CharacterService characterService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CharacterClassResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClasses()
    {
        return Ok(await characterService.GetClassesAsync());
    }
}