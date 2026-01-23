namespace StockDamage.Domain.Entities;

public class SubItemCode : BaseEntity
{
    public int AutoSlNo { get; set; }
    public string SubItemCodeValue { get; set; } = string.Empty;
    public string SubItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Weight { get; set; }
}