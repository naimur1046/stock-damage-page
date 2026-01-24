using Microsoft.AspNetCore.Mvc;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly IStockService _service;

    public StockController(IStockService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StockGetDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("bycode/{subItemCode}")]
    [ProducesResponseType(typeof(StockGetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySubItemCode(string subItemCode)
    {
        var result = await _service.GetBySubItemCodeAsync(subItemCode);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
}
