using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.CreateCart;

/// <summary>
/// Command for creating a new cart (which creates a sale)
/// </summary>
public class CreateCartCommand : IRequest<CreateCartResult>
{
    /// <summary>
    /// User ID (customer)
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Sale date
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Products in the cart
    /// </summary>
    public List<CartProductCommand> Products { get; set; } = new();
}

/// <summary>
/// Product in cart command
/// </summary>
public class CartProductCommand
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Quantity
    /// </summary>
    public int Quantity { get; set; }
}