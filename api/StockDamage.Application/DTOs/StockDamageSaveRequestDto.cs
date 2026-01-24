namespace StockDamage.Application.DTOs;

public class StockDamageSaveRequestDto
{
    public List<StockDamageEntryDto> Entries { get; set; } = new();
}
