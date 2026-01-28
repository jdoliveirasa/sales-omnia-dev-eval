using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.UpdateCart;

/// <summary>
/// Command for updating a cart (sale)
/// </summary>
public class UpdateCartCommand : IRequest<UpdateCartResult>
{
    /// <summary>
    /// Cart ID (Sale ID)
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Date
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Products
    /// </summary>
    public List<UpdateCartProductCommand> Products { get; set; } = new();
}

/// <summary>
/// Product in update cart command
/// </summary>
public class UpdateCartProductCommand
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}