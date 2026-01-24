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

    [HttpGet("voucher")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateVoucherNo()
    {
        var voucherNo = await _service.GenerateVoucherNoAsync();
        return Ok(new { voucherNo });
    }

    [HttpPost("save")]
    [ProducesResponseType(typeof(ApiResponseDto<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveEntries([FromBody] StockDamageSaveRequestDto request)
    {
        var result = await _service.SaveEntriesAsync(request);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }
}
