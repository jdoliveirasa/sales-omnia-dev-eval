using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

/// <summary>
/// Query to retrieve all sales with pagination.
/// </summary>
public class ListSalesQuery : IRequest<ListSalesResult>
{
    /// <summary>
    /// Gets or sets the page number (1-based).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Initializes a new instance of ListSalesQuery.
    /// </summary>
    public ListSalesQuery() { }

    /// <summary>
    /// Initializes a new instance of ListSalesQuery with pagination parameters.
    /// </summary>
    public ListSalesQuery(int page, int pageSize)
    {
        Page = page > 0 ? page : 1;
        PageSize = pageSize > 0 ? pageSize : 10;
    }
}