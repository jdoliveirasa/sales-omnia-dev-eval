namespace Ambev.DeveloperEvaluation.Domain.Repositories;

/// <summary>
/// Repository interface for Product entity operations
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Creates a new product in the repository
    /// </summary>
    /// <param name="product">The product to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created product</returns>
    Task<Entities.Product> CreateAsync(Entities.Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a product by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the product</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The product if found, null otherwise</returns>
    Task<Entities.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a product from the repository
    /// </summary>
    /// <param name="id">The unique identifier of the product to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the product was deleted, false if not found</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a paginated list of products
    /// </summary>
    /// <param name="page">The page number</param>
    /// <param name="size">The number of items per page</param>
    /// <param name="order">The order in which to sort the products</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A paginated list of products</returns>
    Task<IPagedResult<Entities.Product>> GetAllPaginatedAsync(int page, int size, string? order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product in the repository
    /// </summary>
    /// <param name="product">The product to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated product</returns>
    Task<Entities.Product> UpdateAsync(Entities.Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a list of unique categories for products
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A read-only collection of category strings</returns>
    Task<IReadOnlyCollection<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface for paginated results
/// </summary>
public interface IPagedResult<T>
{
    /// <summary>
    /// Gets the items in the current page
    /// </summary>
    List<T> Items { get; }

    /// <summary>
    /// Gets the total number of items across all pages
    /// </summary>
    int TotalCount { get; }

    /// <summary>
    /// Gets the current page number
    /// </summary>
    int CurrentPage { get; }

    /// <summary>
    /// Gets the total number of pages
    /// </summary>
    int TotalPages { get; }
}