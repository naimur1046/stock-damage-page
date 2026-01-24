using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IStockDamageService
{
    Task<string> GenerateVoucherNoAsync();
    Task<ApiResponseDto<bool>> SaveEntriesAsync(StockDamageSaveRequestDto request);
}
