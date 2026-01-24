namespace StockDamage.Domain.Entities;

public class Stock : BaseEntity
{
    public string SubItemCode { get; set; } = string.Empty;
    public decimal StockQuantity { get; set; }
}
