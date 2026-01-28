using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

/// <summary>
/// Command for retrieving a list of products with pagination
/// </summary>
public class ListProductsCommand : IRequest<ListProductsResult>
{
    /// <summary>
    /// Page number (default: 1)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Page size (default: 10)
    /// </summary>
    public int Size { get; set; } = 10;

    /// <summary>
    /// Ordering expression
    /// </summary>
    public string? Order { get; set; }
}