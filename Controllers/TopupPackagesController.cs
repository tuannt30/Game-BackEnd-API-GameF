using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/topup-packages")]
public sealed class TopupPackagesController(TopupService topupService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TopupPackageResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPackages()
    {
        return Ok(await topupService.GetPackagesAsync());
    }
}