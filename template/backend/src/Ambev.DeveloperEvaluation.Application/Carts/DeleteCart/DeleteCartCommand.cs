using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.DeleteCart;

/// <summary>
/// Command for deleting (cancelling) a cart
/// </summary>
public class DeleteCartCommand : IRequest<DeleteCartResult>
{
    /// <summary>
    /// Cart ID (Sale ID)
    /// </summary>
    public Guid Id { get; set; }
}