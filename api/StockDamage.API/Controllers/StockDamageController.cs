using Microsoft.AspNetCore.Mvc;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;


namespace StockDamage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockDamageController : ControllerBase
{
    private readonly IStockDamageService _service;

    public StockDamageController(IStockDamageService service)
    {
        _service = service;
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save(List<StockDamageCreateDto> items)
    {
        await _service.SaveStockDamageAsync(items);
        return Ok("Saved Successfully");
    }
}
