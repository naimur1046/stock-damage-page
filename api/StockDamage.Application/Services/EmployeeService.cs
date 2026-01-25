using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EmployeeGetDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();
        return employees.Select(e => new EmployeeGetDto
        {
            Id = e.Id,
            EmployeeCode = e.EmployeeCode,
            EmployeeName = e.EmployeeName
        }).ToList();
    }
}
