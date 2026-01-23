namespace StockDamage.Application.DTOs;

public class StockDamageCreateDto
{
    public string WarehouseName { get; set; }
    public string SubItemCode { get; set; }
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public string Comments { get; set; }
}