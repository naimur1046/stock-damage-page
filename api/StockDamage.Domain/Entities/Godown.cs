namespace StockDamage.Domain.Entities;

public class Godown : BaseEntity
{
    public int AutoSlNo { get; set; }
    public string GodownNo { get; set; } = string.Empty;
    public string GodownName { get; set; } = string.Empty;
}