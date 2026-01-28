using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSaleById;

/// <summary>
/// Query to retrieve a sale by its ID.
/// </summary>
public class GetSaleByIdQuery : IRequest<GetSaleByIdResult>
{
    /// <summary>
    /// Gets or sets the sale ID to retrieve.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Initializes a new instance of GetSaleByIdQuery.
    /// </summary>
    public GetSaleByIdQuery(Guid id)
    {
        Id = id;
    }
}