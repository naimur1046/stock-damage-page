using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage.Application.Services;

public class StockDamageService : IStockDamageService
{
    private readonly IStockDamageRepository _repository;

    public StockDamageService(IStockDamageRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> GenerateVoucherNoAsync()
    {
        return await _repository.GenerateVoucherNoAsync();
    }

    public async Task<ApiResponseDto<bool>> SaveEntriesAsync(StockDamageSaveRequestDto request)
    {
        try
        {
            if (request.Entries == null || !request.Entries.Any())
            {
                return ApiResponseDto<bool>.ErrorResponse("No entries to save.");
            }

            var entries = request.Entries.Select(dto => new StockDamageEntry
            {
                VoucherNo = dto.VoucherNo,
                Date = dto.Date,
                GodownAutoSlNo = dto.GodownAutoSlNo,
                WarehouseName = dto.WarehouseName,
                SubItemAutoSlNo = dto.SubItemAutoSlNo,
                ItemName = dto.ItemName,
                ItemCode = dto.ItemCode,
                Unit = dto.Unit,
                Stock = dto.Stock,
                BatchNo = dto.BatchNo,
                CurrencyAutoSlNo = dto.CurrencyAutoSlNo,
                CurrencyName = dto.CurrencyName,
                Quantity = dto.Quantity,
                Rate = dto.Rate,
                AmountIn = dto.AmountIn,
                ExchangeRateInBDT = dto.ExchangeRateInBDT,
                TotalAmount = dto.TotalAmount,
                DrACHead = dto.DrACHead,
                EmployeeAutoSlNo = dto.EmployeeAutoSlNo,
                EmployeeName = dto.EmployeeName,
                Comments = dto.Comments,
                CreatedDate = DateTime.Now
            }).ToList();

            await _repository.SaveEntriesAsync(entries);

            return ApiResponseDto<bool>.SuccessResponse(true, "Stock damage entries saved successfully.");
        }
        catch (Exception ex)
        {
            return ApiResponseDto<bool>.ErrorResponse($"Error saving entries: {ex.Message}");
        }
    }
}
