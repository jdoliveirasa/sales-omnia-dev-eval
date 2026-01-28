using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProduct;

/// <summary>
/// Command for retrieving a product by ID
/// </summary>
public class GetProductCommand : IRequest<GetProductResult>
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid Id { get; set; }
}