using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockDamage._Infrastructure.Context;
using StockDamage.Domain.Entities;

namespace StockDamage._Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, ILogger? logger = null)
    {
        try
        {
            await context.Database.MigrateAsync();
            
            await SeedGodownsAsync(context, logger);
            await SeedSubItemCodesAsync(context, logger);
            await SeedStocksAsync(context, logger);
            await SeedCurrenciesAsync(context, logger);
            await SeedEmployeesAsync(context, logger);

            logger?.LogInformation("Database initialization completed successfully");
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "An error occurred while initializing the database");
            throw;
        }
    }

    private static async Task SeedGodownsAsync(ApplicationDbContext context, ILogger? logger)
    {
        if (await context.Godowns.AnyAsync())
        {
            logger?.LogInformation("Godowns already seeded, skipping...");
            return;
        }

        var godowns = new List<Godown>
        {
            new() { GodownNo = "GDN001", GodownName = "Main Warehouse" },
            new() { GodownNo = "GDN002", GodownName = "Secondary Warehouse" }
        };

        await context.Godowns.AddRangeAsync(godowns);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} godowns", godowns.Count);
    }

    private static async Task SeedSubItemCodesAsync(ApplicationDbContext context, ILogger? logger)
    {
        if (await context.SubItemCodes.AnyAsync())
        {
            logger?.LogInformation("SubItemCodes already seeded, skipping...");
            return;
        }

        var subItemCodes = new List<SubItemCode>
        {
            new() { SubItemCodeValue = "ITEM001", SubItemName = "Steel Rod 10mm", Unit = "KG", Weight = 1.5m },
            new() { SubItemCodeValue = "ITEM002", SubItemName = "Cement Bag 50kg", Unit = "BAG", Weight = 50m },
            new() { SubItemCodeValue = "ITEM003", SubItemName = "Paint Can 5L", Unit = "CAN", Weight = 5.5m }
        };

        await context.SubItemCodes.AddRangeAsync(subItemCodes);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} sub item codes", subItemCodes.Count);
    }

    private static async Task SeedStocksAsync(ApplicationDbContext context, ILogger? logger)
    {
        if (await context.Stocks.AnyAsync())
        {
            logger?.LogInformation("Stocks already seeded, skipping...");
            return;
        }

        var stocks = new List<Stock>
        {
            new() { SubItemCode = "ITEM001", StockQuantity = 500m },
            new() { SubItemCode = "ITEM002", StockQuantity = 200m },
            new() { SubItemCode = "ITEM003", StockQuantity = 150m }
        };

        await context.Stocks.AddRangeAsync(stocks);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} stocks", stocks.Count);
    }

    private static async Task SeedCurrenciesAsync(ApplicationDbContext context, ILogger? logger)
    {
        if (await context.Currencies.AnyAsync())
        {
            logger?.LogInformation("Currencies already seeded, skipping...");
            return;
        }

        var currencies = new List<Currency>
        {
            new() { CurrencyName = "BDT", ConversionRate = 1.0m },
            new() { CurrencyName = "USD", ConversionRate = 110.50m },
            new() { CurrencyName = "EUR", ConversionRate = 120.75m }
        };

        await context.Currencies.AddRangeAsync(currencies);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} currencies", currencies.Count);
    }

    private static async Task SeedEmployeesAsync(ApplicationDbContext context, ILogger? logger)
    {
        if (await context.Employees.AnyAsync())
        {
            logger?.LogInformation("Employees already seeded, skipping...");
            return;
        }

        var employees = new List<Employee>
        {
            new() { EmployeeCode = "EMP001", EmployeeName = "John Doe" },
            new() { EmployeeCode = "EMP002", EmployeeName = "Jane Smith" },
            new() { EmployeeCode = "EMP003", EmployeeName = "Robert Johnson" }
        };

        await context.Employees.AddRangeAsync(employees);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} employees", employees.Count);
    }
}
