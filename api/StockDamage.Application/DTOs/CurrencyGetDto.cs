namespace StockDamage.Application.DTOs;

public class CurrencyGetDto
{
    public int Id { get; set; }
    public string CurrencyName { get; set; } = string.Empty;
    public decimal ConversionRate { get; set; }
}
