using Microsoft.AspNetCore.Mvc;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GodownController : ControllerBase
{
    private readonly IGodownService _godownService;

    public GodownController(IGodownService godownService)
    {
        _godownService = godownService;
    }
    
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GodownGetDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _godownService.GetGodownsAsync();
        return Ok(result);
    }
}