namespace StockDamage.Application.DTOs;

public class StockDamageEntryGetDto
{
    public int Id { get; set; }
    public string VoucherNo { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int GodownAutoSlNo { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int SubItemAutoSlNo { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string BatchNo { get; set; } = string.Empty;
    public decimal Stock { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal TotalAmount { get; set; }
    public int CurrencyAutoSlNo { get; set; }
    public string CurrencyName { get; set; } = string.Empty;
    public decimal ExchangeRateInBDT { get; set; }
    public decimal AmountIn { get; set; }
    public int EmployeeAutoSlNo { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string DrACHead { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
