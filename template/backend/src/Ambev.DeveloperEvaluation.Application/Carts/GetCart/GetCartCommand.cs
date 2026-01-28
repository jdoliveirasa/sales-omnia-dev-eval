using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Carts.GetCart;

/// <summary>
/// Command for getting a cart by ID
/// </summary>
public class GetCartCommand : IRequest<GetCartResult>
{
    /// <summary>
    /// Cart ID (Sale ID)
    /// </summary>
    public Guid Id { get; set; }
}