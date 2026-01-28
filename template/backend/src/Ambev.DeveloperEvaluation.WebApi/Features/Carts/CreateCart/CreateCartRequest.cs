using System.ComponentModel.DataAnnotations;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

/// <summary>
/// Request model for creating a cart
/// </summary>
public class CreateCartRequest
{
    /// <summary>
    /// User ID
    /// </summary>
    [Required(ErrorMessage = "User ID is required")]
    public Guid UserId { get; set; }

    /// <summary>
    /// Cart date
    /// </summary>
    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }

    /// <summary>
    /// Products in the cart
    /// </summary>
    [Required(ErrorMessage = "Products are required")]
    [MinLength(1, ErrorMessage = "At least one product is required")]
    public List<CartProductRequest> Products { get; set; } = new();
}

/// <summary>
/// Cart product request model
/// </summary>
public class CartProductRequest
{
    /// <summary>
    /// Product ID
    /// </summary>
    [Required(ErrorMessage = "Product ID is required")]
    public Guid ProductId { get; set; }

    /// <summary>
    /// Product quantity
    /// </summary>
    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public int Quantity { get; set; }
}