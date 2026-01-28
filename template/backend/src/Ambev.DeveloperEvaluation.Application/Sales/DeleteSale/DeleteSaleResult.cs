namespace Ambev.DeveloperEvaluation.Application.Sales.DeleteSale;

/// <summary>
/// Result of a delete sale operation.
/// </summary>
public class DeleteSaleResult
{
    /// <summary>
    /// Gets or sets a message indicating the deletion was successful.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ID of the deleted sale.
    /// </summary>
    public Guid DeletedSaleId { get; set; }
}