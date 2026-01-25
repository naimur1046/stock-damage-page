using StockDamage.Application.Interfaces.Repositories;
using StockDamage.Domain.Entities;

namespace StockDamage.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<StockDamageEntry> StockDamageEntries { get; }
    IStockDamageRepository StockDamageRepository { get; }
    IGodownRepository GodownRepository { get; }
    ICurrencyRepository CurrencyRepository { get; }
    IEmployeeRepository EmployeeRepository { get; }
    IStockRepository StockRepository { get; }
    ISubItemCodeRepository SubItemCodeRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
