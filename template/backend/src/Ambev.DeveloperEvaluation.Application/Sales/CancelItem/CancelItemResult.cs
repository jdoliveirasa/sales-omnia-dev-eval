namespace Ambev.DeveloperEvaluation.Application.Sales.CancelItem;

/// <summary>
/// Result of a cancel item operation.
/// </summary>
public class CancelItemResult
{
    /// <summary>
    /// Gets or sets the sale ID.
    /// </summary>
    public Guid SaleId { get; set; }

    /// <summary>
    /// Gets or sets the item ID that was cancelled.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// Gets or sets the new total amount after cancellation.
    /// </summary>
    public decimal NewTotalAmount { get; set; }

    /// <summary>
    /// Gets or sets a message indicating the cancellation was successful.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}