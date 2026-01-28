namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Result of creating a cart
/// </summary>
public class CreateCartResult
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
    /// Customer ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Sale date
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Total amount
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Total number of items in the cart
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Products in the cart
    /// </summary>
    public List<CartProductResult> Products { get; set; } = new();
}

/// <summary>
/// Product in cart result
/// </summary>
public class CartProductResult
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Unit price
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Total (with discount if applicable)
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Discount applied
    /// </summary>
    public decimal Discount { get; set; }
}