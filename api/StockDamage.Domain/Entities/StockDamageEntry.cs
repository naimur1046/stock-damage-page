namespace StockDamage.Domain.Entities;

public class StockDamageEntry : BaseEntity
{
    public string VoucherNo { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int GodownAutoSlNo { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int SubItemAutoSlNo { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public string BatchNo { get; set; } = "NA";
    public int CurrencyAutoSlNo { get; set; }
    public string CurrencyName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal AmountIn { get; set; }
    public decimal ExchangeRateInBDT { get; set; }
    public decimal TotalAmount { get; set; }
    public string DrACHead { get; set; } = "Stock Damage";
    public int EmployeeAutoSlNo { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}
