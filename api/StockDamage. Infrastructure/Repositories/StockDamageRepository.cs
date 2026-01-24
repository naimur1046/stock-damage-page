using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StockDamage._Infrastructure.Context;
using StockDamage.Application.Interfaces;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Repositories;

public class StockDamageRepository : IStockDamageRepository
{
    private readonly ApplicationDbContext _context;

    public StockDamageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StockDamageEntry>> GetAllAsync()
    {
        return await _context.StockDamageEntries
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedDate)
            .ToListAsync();
    }

    public async Task<string> GenerateVoucherNoAsync()
    {
        var today = DateTime.Today;
        var prefix = $"SD-{today:yyyyMMdd}-";

        var lastVoucher = await _context.StockDamageEntries
            .AsNoTracking()
            .Where(s => s.VoucherNo.StartsWith(prefix))
            .OrderByDescending(s => s.VoucherNo)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastVoucher != null)
        {
            var lastNumberStr = lastVoucher.VoucherNo.Replace(prefix, "");
            if (int.TryParse(lastNumberStr, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"{prefix}{nextNumber:D4}";
    }

    public async Task SaveEntriesAsync(IEnumerable<StockDamageEntry> entries)
    {
        foreach (var entry in entries)
        {
            var parameters = new[]
            {
                new SqlParameter("@VoucherNo", entry.VoucherNo),
                new SqlParameter("@Date", entry.Date),
                new SqlParameter("@GodownAutoSlNo", entry.GodownAutoSlNo),
                new SqlParameter("@WarehouseName", entry.WarehouseName),
                new SqlParameter("@SubItemAutoSlNo", entry.SubItemAutoSlNo),
                new SqlParameter("@ItemName", entry.ItemName),
                new SqlParameter("@ItemCode", entry.ItemCode),
                new SqlParameter("@Unit", entry.Unit),
                new SqlParameter("@Stock", entry.Stock),
                new SqlParameter("@BatchNo", entry.BatchNo),
                new SqlParameter("@CurrencyAutoSlNo", entry.CurrencyAutoSlNo),
                new SqlParameter("@CurrencyName", entry.CurrencyName),
                new SqlParameter("@Quantity", entry.Quantity),
                new SqlParameter("@Rate", entry.Rate),
                new SqlParameter("@AmountIn", entry.AmountIn),
                new SqlParameter("@ExchangeRateInBDT", entry.ExchangeRateInBDT),
                new SqlParameter("@TotalAmount", entry.TotalAmount),
                new SqlParameter("@DrACHead", entry.DrACHead),
                new SqlParameter("@EmployeeAutoSlNo", entry.EmployeeAutoSlNo),
                new SqlParameter("@EmployeeName", entry.EmployeeName),
                new SqlParameter("@Comments", entry.Comments ?? string.Empty)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC SP_StockDamage_Save @VoucherNo, @Date, @GodownAutoSlNo, @WarehouseName, " +
                "@SubItemAutoSlNo, @ItemName, @ItemCode, @Unit, @Stock, @BatchNo, " +
                "@CurrencyAutoSlNo, @CurrencyName, @Quantity, @Rate, @AmountIn, " +
                "@ExchangeRateInBDT, @TotalAmount, @DrACHead, @EmployeeAutoSlNo, @EmployeeName, @Comments",
                parameters);
        }
    }
}
