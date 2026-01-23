namespace StockDamage.Domain.Entities;

public class StockDamage
{
    public int Id { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string SubItemCode { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public string Comments { get; set; } = string.Empty;
}