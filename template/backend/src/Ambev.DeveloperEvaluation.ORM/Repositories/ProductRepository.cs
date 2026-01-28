using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of IProductRepository using Entity Framework Core
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of ProductRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public ProductRepository(DefaultContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Creates a new product in the database
    /// </summary>
    /// <param name="product">The product to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created product</returns>
    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }

    /// <summary>
    /// Retrieves a product by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the product</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The product if found, null otherwise</returns>
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product ID must be a non-empty Guid", nameof(id));

        return await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <summary>
    /// Retrieves all products with pagination and sorting
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="size">Number of items per page</param>
    /// <param name="order">Ordering expression (e.g., "price desc, title asc")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of products</returns>
    public async Task<IPagedResult<Product>> GetAllPaginatedAsync(
        int page = 1,
        int size = 10,
        string? order = null,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0)
            throw new ArgumentException("Page must be greater than 0", nameof(page));

        if (size <= 0)
            throw new ArgumentException("Size must be greater than 0", nameof(size));

        var query = _context.Products.AsQueryable();

        // Aplicar ordenação se fornecida
        if (!string.IsNullOrWhiteSpace(order))
        {
            try
            {
                query = query.OrderBy(order);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Invalid order expression: {order}", ex);
            }
        }
        else
        {
            // Ordenação padrão
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PaginatedList<Product>(items, totalCount, page, size);
    }

    /// <summary>
    /// Retrieves products by category with pagination
    /// </summary>
    /// <param name="category">The product category</param>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="size">Number of items per page</param>
    /// <param name="order">Ordering expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of products in the category</returns>
    public async Task<PaginatedList<Product>> GetByCategoryPaginatedAsync(
        string category,
        int page = 1,
        int size = 10,
        string? order = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be null or empty", nameof(category));

        if (page <= 0)
            throw new ArgumentException("Page must be greater than 0", nameof(page));

        if (size <= 0)
            throw new ArgumentException("Size must be greater than 0", nameof(size));

        var query = _context.Products
            .Where(p => p.Category.ToLower() == category.ToLower())
            .AsQueryable();

        // Apply ordering if provided
        if (!string.IsNullOrWhiteSpace(order))
        {
            try
            {
                query = query.OrderBy(order);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Invalid order expression: {order}", ex);
            }
        }
        else
        {
            // Default ordering
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return new PaginatedList<Product>(items, totalCount, page, size);
    }

    /// <summary>
    /// Retrieves a list of unique categories for products
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A read-only collection of category strings</returns>
    public async Task<IReadOnlyCollection<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _context.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
        return categories.AsReadOnly();
    }

    /// <summary>
    /// Updates an existing product in the database
    /// </summary>
    /// <param name="product">The product to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated product</returns>
    public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (product.Id == Guid.Empty)
            throw new ArgumentException("Product ID must be a non-empty Guid", nameof(product));

        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);

        if (existingProduct == null)
            throw new KeyNotFoundException($"Product with ID {product.Id} not found");

        _context.Entry(existingProduct).CurrentValues.SetValues(product);
        await _context.SaveChangesAsync(cancellationToken);

        return existingProduct;
    }

    /// <summary>
    /// Deletes a product from the database
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the product was deleted, false if not found</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product ID must be a non-empty Guid", nameof(id));

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Checks if a product exists by its ID
    /// </summary>
    /// <param name="id">The product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the product exists, false otherwise</returns>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product ID must be a non-empty Guid", nameof(id));

        return await _context.Products
            .AnyAsync(p => p.Id == id, cancellationToken);
    }
}

public class PaginatedList<T> : IPagedResult<T>
{
    public List<T> Items { get; }
    public int TotalCount { get; }
    public int PageIndex { get; }
    public int PageSize { get; }

    // Implementação das propriedades exigidas pela interface IPagedResult<T>
    public int CurrentPage => PageIndex;
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public PaginatedList(List<T> items, int totalCount, int pageIndex, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
    }
}