using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of ISaleRepository using Entity Framework Core
/// </summary>
public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of SaleRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public SaleRepository(DefaultContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Adds a new sale to the repository.
    /// </summary>
    public async Task AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        if (sale == null)
            throw new ArgumentNullException(nameof(sale));

        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Updates an existing sale in the repository.
    /// </summary>
    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        if (sale == null)
            throw new ArgumentNullException(nameof(sale));

        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Deletes a sale from the repository.
    /// </summary>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await GetByIdAsync(id, cancellationToken);
        if (sale != null)
        {
            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Gets a sale by its ID.
    /// </summary>
    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Use Entry to load the collection explicitly
        var sale = await _context.Sales
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (sale != null)
        {
            await _context.Entry(sale)
                .Collection("_items")
                .LoadAsync(cancellationToken);
        }

        return sale;
    }

    /// <summary>
    /// Gets a sale by its sale number.
    /// </summary>
    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        var sale = await _context.Sales
            .FirstOrDefaultAsync(s => s.SaleNumber == saleNumber, cancellationToken);

        if (sale != null)
        {
            await _context.Entry(sale)
                .Collection("_items")
                .LoadAsync(cancellationToken);
        }

        return sale;
    }

    /// <summary>
    /// Gets all sales with pagination.
    /// </summary>
    public async Task<(List<Sale> Sales, int Total)> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        // First get the total count without loading items
        var total = await _context.Sales.CountAsync(cancellationToken);

        // Then get the page of sales
        var sales = await _context.Sales
            .OrderByDescending(s => s.SaleDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Load items for each sale
        foreach (var sale in sales)
        {
            await _context.Entry(sale)
                .Collection("_items")
                .LoadAsync(cancellationToken);
        }

        return (sales, total);
    }

    /// <summary>
    /// Gets all sales for a specific customer.
    /// </summary>
    public async Task<List<Sale>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var sales = await _context.Sales
            .Where(s => s.Customer.ExternalId == customerId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);

        foreach (var sale in sales)
        {
            await _context.Entry(sale)
                .Collection("_items")
                .LoadAsync(cancellationToken);
        }

        return sales;
    }

    /// <summary>
    /// Gets all sales for a specific branch.
    /// </summary>
    public async Task<List<Sale>> GetByBranchIdAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        var sales = await _context.Sales
            .Where(s => s.Branch.ExternalId == branchId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);

        foreach (var sale in sales)
        {
            await _context.Entry(sale)
                .Collection("_items")
                .LoadAsync(cancellationToken);
        }

        return sales;
    }
}