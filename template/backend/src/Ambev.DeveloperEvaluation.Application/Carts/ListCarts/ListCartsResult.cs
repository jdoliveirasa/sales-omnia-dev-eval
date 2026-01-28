namespace Ambev.DeveloperEvaluation.Application.Carts.ListCarts;

/// <summary>
/// Result of listing carts
/// </summary>
public class ListCartsResult
{
    /// <summary>
    /// List of carts (sales)
    /// </summary>
    public List<CartDto> Data { get; set; } = new();

    /// <summary>
    /// Total number of items
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Current page
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Total pages
    /// </summary>
    public int TotalPages { get; set; }
}

/// <summary>
/// Cart DTO
/// </summary>
public class CartDto
{
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}