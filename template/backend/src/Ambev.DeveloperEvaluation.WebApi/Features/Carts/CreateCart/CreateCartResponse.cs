namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

/// <summary>
/// Response model for created cart
/// </summary>
public class CreateCartResponse
{
    /// <summary>
    /// Sale ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Sale number
    /// </summary>
    public string SaleNumber { get; set; } = string.Empty;

    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Cart date
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Total amount
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Products in the cart
    /// </summary>
    public List<CartProductResponse> Products { get; set; } = new();
}

/// <summary>
/// Cart product response model
/// </summary>
public class CartProductResponse
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Product quantity
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Unit price
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Total amount (with discount)
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Discount applied
    /// </summary>
    public decimal Discount { get; set; }
}