namespace StockDamage.Application.DTOs;

public class StockGetDto
{
    public int Id { get; set; }
    public string SubItemCode { get; set; } = string.Empty;
    public decimal StockQuantity { get; set; }
}
