using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetAllAsync();
}
