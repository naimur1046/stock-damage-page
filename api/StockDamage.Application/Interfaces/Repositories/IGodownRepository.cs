using StockDamage.Application.DTOs;
using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IGodownRepository
{
    Task<IReadOnlyList<Godown>> GetAllAsync();
}