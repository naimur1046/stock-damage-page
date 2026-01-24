namespace StockDamage.Application.DTOs;

public class SubItemCodeGetDto
{
    public int Id { get; set; }
    public string SubItemCode { get; set; } = string.Empty;
    public string SubItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Weight { get; set; }
}
