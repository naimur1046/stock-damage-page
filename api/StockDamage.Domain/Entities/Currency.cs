namespace StockDamage.Domain.Entities;

public class Currency : BaseEntity
{
    public string CurrencyName  { get; set; } = string.Empty;
    public double ConversionRate  { get; set; }
}