using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class StockDamageService : IStockDamageService
{
    private readonly IStockDamageRepository _repository;

    public StockDamageService(IStockDamageRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<StockDamageEntryGetDto>> GetStockDamageEntriesAsync()
    {
        var entries = await _repository.GetAllAsync();

        return entries.Select(e => new StockDamageEntryGetDto
        {
            Id = e.Id,
            VoucherNo = e.VoucherNo,
            Date = e.Date,
            GodownAutoSlNo = e.GodownAutoSlNo,
            WarehouseName = e.WarehouseName,
            SubItemAutoSlNo = e.SubItemAutoSlNo,
            ItemCode = e.ItemCode,
            ItemName = e.ItemName,
            BatchNo = e.BatchNo,
            Stock = e.Stock,
            Unit = e.Unit,
            Quantity = e.Quantity,
            Rate = e.Rate,
            TotalAmount = e.TotalAmount,
            CurrencyAutoSlNo = e.CurrencyAutoSlNo,
            CurrencyName = e.CurrencyName,
            ExchangeRateInBDT = e.ExchangeRateInBDT,
            AmountIn = e.AmountIn,
            EmployeeAutoSlNo = e.EmployeeAutoSlNo,
            EmployeeName = e.EmployeeName,
            DrACHead = e.DrACHead,
            Comments = e.Comments,
            CreatedDate = e.CreatedDate
        }).ToList();
    }

    public async Task<StockDamageEntryGetDto?> GetStockDamageEntryByIdAsync(int id)
    {
        var entry = await _repository.GetByIdAsync(id);

        if (entry == null)
            return null;

        return new StockDamageEntryGetDto
        {
            Id = entry.Id,
            VoucherNo = entry.VoucherNo,
            Date = entry.Date,
            GodownAutoSlNo = entry.GodownAutoSlNo,
            WarehouseName = entry.WarehouseName,
            SubItemAutoSlNo = entry.SubItemAutoSlNo,
            ItemCode = entry.ItemCode,
            ItemName = entry.ItemName,
            BatchNo = entry.BatchNo,
            Stock = entry.Stock,
            Unit = entry.Unit,
            Quantity = entry.Quantity,
            Rate = entry.Rate,
            TotalAmount = entry.TotalAmount,
            CurrencyAutoSlNo = entry.CurrencyAutoSlNo,
            CurrencyName = entry.CurrencyName,
            ExchangeRateInBDT = entry.ExchangeRateInBDT,
            AmountIn = entry.AmountIn,
            EmployeeAutoSlNo = entry.EmployeeAutoSlNo,
            EmployeeName = entry.EmployeeName,
            DrACHead = entry.DrACHead,
            Comments = entry.Comments,
            CreatedDate = entry.CreatedDate
        };
    }
}
