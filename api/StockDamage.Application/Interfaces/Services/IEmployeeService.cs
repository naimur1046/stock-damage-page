using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeGetDto>> GetAllAsync();
}
